using FYP.DataAccess.Repository.IRepository;
using FYP.Models;
using FYP.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

namespace FYP.Web.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;

        public PaymentController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }


        public IActionResult Index(int campaignId, int rewardId, double amount)
        {
            Campaign campaign = _unitOfWork.Campaign.Get(x => x.Id == campaignId);


            ApplicationUser loggedInUser = getLoggedInUser();

            PaymentVM paymentVM = new PaymentVM()
            {
                Campaign = campaign,
                RewardId = rewardId,
                Amount = amount,
                User = loggedInUser
            };


            return View(paymentVM);
        }













        public IActionResult Contribution(int campaignId, double amount)
        {
            var campaign = _unitOfWork.Campaign.Get(c => c.Id == campaignId);

            ApplicationUser loggedInUser = getLoggedInUser();


            var model = new PaymentVM
            {
                Campaign = campaign,
                Amount = amount,
                User = loggedInUser
            };

            return View("Index", model);


        }



        [HttpPost]
        public IActionResult CreateStripeSession(int campaignId, int rewardId, double amount)
        {
            Campaign campaign = _unitOfWork.Campaign.Get(x => x.Id == campaignId);
            var user = getLoggedInUser();

            // stripe logic
            var domain = "https://localhost:7028/";

            var options = new SessionCreateOptions
            {
                SuccessUrl = domain + $"Admin/Payment/PaymentSuccess?campaignId={campaignId}&rewardId={rewardId}&amount={amount}&sessionId={{CHECKOUT_SESSION_ID}}",
                CancelUrl = domain + $"Admin/Payment/PaymentFailure?campaignId={campaignId}&rewardId={rewardId}&amount={amount}&userId={user.Id}/",
                Mode = "payment",
                LineItems = new List<SessionLineItemOptions>()
                {
                    new SessionLineItemOptions()
                    {
                        PriceData = new SessionLineItemPriceDataOptions()
                        {
                            Currency = "pkr",
                            UnitAmount = (long)((amount+100) * 100),   // 20rs => 2,000paisa. stripe accepts payment in smallest unit of currency.
                            ProductData = new SessionLineItemPriceDataProductDataOptions()
                            {
                                Name = $"{campaign.Title} Contribution"
                            }
                        },
                        Quantity=1,
                    }
                },


            };


            SessionService service = new SessionService();


            // this contains sessionId and paymentIntentId
            Session session = service.Create(options);



            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);


        }





        public IActionResult PaymentSuccess(int campaignId, int rewardId, double amount, string sessionId)
        {
            ApplicationUser userFromdB = getLoggedInUser();

            Payment payment = new()
            {
                UserId = userFromdB.Id,
                Amount = amount,
                CampaignId = campaignId,
                RewardId = rewardId > 0 ? rewardId : null,
                PaymentMethod = "Stripe",
            };


            _unitOfWork.PaymentRepository.Add(payment);
            _unitOfWork.Save();

            SessionService service = new SessionService();
            Session session = service.Get(sessionId);

            if (session.PaymentStatus.ToLower() == "paid")
            {
                payment.Status = session.PaymentStatus;
                payment.PaymentIntentId = session.PaymentIntentId;
                payment.SessionId = sessionId;
                _unitOfWork.PaymentRepository.Update(payment);

            }

            Campaign campaignFromDb = _unitOfWork.Campaign.Get(x => x.Id == campaignId);
            campaignFromDb.RaisedAmount = campaignFromDb.RaisedAmount + amount;

            if(campaignFromDb.RaisedAmount >= campaignFromDb.TargetAmount)
            {
                TempData["success"] = "Campaign Target Reached";
                _unitOfWork.Campaign.Remove(campaignFromDb);
            }

            _unitOfWork.Save();



            return View();
        }


        public IActionResult PaymentFailure()
        {
            return View();
        }






        private ApplicationUser getLoggedInUser()
        {
            string userIdOfLoggedInUser = _userManager.GetUserId(User);

            return _unitOfWork.ApplicationUser.Get(x => x.Id == userIdOfLoggedInUser);

        }
    }
}
