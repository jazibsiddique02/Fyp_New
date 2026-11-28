using FYP.DataAccess.Data;
using FYP.DataAccess.Repository;
using FYP.DataAccess.Repository.IRepository;
using FYP.Models;
using FYP.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;



namespace FYP.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CampaignsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly UserManager<IdentityUser> _userManager;

        public CampaignsController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _userManager = userManager;
        }

        // GET: Admin/Campaigns
        public IActionResult Index()
        {
            List<Campaign> campaigns = _unitOfWork.Campaign.GetAll(includeProperties: "Category").ToList();
            return View(campaigns);
        }

        // GET: Admin/Campaigns/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            CampaignRewardVM campaignRewardVM = new CampaignRewardVM()
            {
                Campaign = _unitOfWork.Campaign.Get(x => x.Id == id, includeProperties: "Category"),
                Rewards = _unitOfWork.Rewards.GetAll(x => x.CampaignId == id).ToList()
            };

            campaignRewardVM.Campaign.CampaignImages = _unitOfWork.CampaignImage.GetAll(x => x.CampaignId == campaignRewardVM.Campaign.Id).ToList();



            return View(campaignRewardVM);
        }






        [Authorize]
        // GET: Admin/Campaigns/Upsert
        public IActionResult Upsert(int? id)
        {
            CampaignCategoryVM campaignCategoryVM = new()
            {
                Campaign = new Campaign(),

                CategoryList = _unitOfWork.Category.GetAll().Select(u => new SelectListItem
                {
                    Text = u.CategoryName,
                    Value = u.Id.ToString()
                })
            };


            if (id == null || id == 0)
            {
                return View(campaignCategoryVM);
            }
            else
            {
                campaignCategoryVM.Campaign = _unitOfWork.Campaign.Get(x => x.Id == id, includeProperties: "Category,CampaignImages");
                return View(campaignCategoryVM);

            }
        }



        // POST: Admin/Campaigns/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(CampaignCategoryVM campaignCategoryVM, List<IFormFile> files)
        {
            campaignCategoryVM.Campaign.CreatedAt = DateTime.Now;

            campaignCategoryVM.Campaign.UserId = _userManager.GetUserId(User);

            campaignCategoryVM.Campaign.RaisedAmount = Math.Truncate(campaignCategoryVM.Campaign.RaisedAmount);

            campaignCategoryVM.Campaign.TargetAmount = Math.Truncate(campaignCategoryVM.Campaign.TargetAmount);

            if (ModelState.IsValid)
            {
                // first add campaign to db so that you can get the id of the added campaign.

                if (campaignCategoryVM.Campaign.Id == 0)
                {
                    _unitOfWork.Campaign.Add(campaignCategoryVM.Campaign);
                    _unitOfWork.Save();
                }
                else
                {
                    _unitOfWork.Campaign.Update(campaignCategoryVM.Campaign);
                    _unitOfWork.Save();

                }

                var wwwRootPath = _webHostEnvironment.WebRootPath;
                if (files != null)
                {
                    foreach (IFormFile file in files)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                        string campaignImagePath = @"images\campaign\campaign-" + campaignCategoryVM.Campaign.Id;

                        string finalPath = Path.Combine(wwwRootPath, campaignImagePath);
                        if (!Directory.Exists(finalPath))
                        {
                            Directory.CreateDirectory(finalPath);
                        }


                        using (var fileStream = new FileStream(Path.Combine(finalPath, fileName), FileMode.Create))
                        {
                            // Copies the uploaded file to campaign directory of wwwroot folder with new filename

                            file.CopyTo(fileStream);
                        }

                        CampaignImage campaignImage = new()
                        {
                            ImageUrl = @"\" + campaignImagePath + @"\" + fileName,
                            CampaignId = campaignCategoryVM.Campaign.Id
                        };


                        // now adding the individual CampaignImage obj in List<CampaignImage> in Campaign model

                        // if CampaignImages in Campaign model is null, initialize it

                        if (campaignCategoryVM.Campaign.CampaignImages == null)
                        {
                            campaignCategoryVM.Campaign.CampaignImages = new List<CampaignImage>();
                        }

                        campaignCategoryVM.Campaign.CampaignImages.Add(campaignImage);
                    }

                    _unitOfWork.Campaign.Update(campaignCategoryVM.Campaign);
                    _unitOfWork.Save();
                }

                TempData["success"] = "Campaign created/updated successfully";


                return RedirectToAction("Create", "Rewards", new { campaignId = campaignCategoryVM.Campaign.Id });

            }
            else
            {

                campaignCategoryVM.CategoryList = _unitOfWork.Category.GetAll().Select(u => new SelectListItem
                {
                    Text = u.CategoryName,
                    Value = u.Id.ToString()
                });
                return View(campaignCategoryVM);

            }
        }


        [HttpPost]
        //posting an empty form on finalize campaign button click in reward creation form
        public IActionResult FinalizeCampaign()
        {
            TempData["success"] = "Campaign created/updated successfully!";
            return RedirectToAction(nameof(GetAllCampaignCards));
        }










        private bool CampaignExists(int id)
        {
            var campaign = _unitOfWork.Campaign.Get(x => x.Id == id);
            return campaign != null;
        }






        [HttpGet]
        public IActionResult DeleteImage(int imageId)
        {

            CampaignImage campaignImage = _unitOfWork.CampaignImage.Get(x => x.Id == imageId);

            int campaignId = campaignImage.CampaignId;
            if (campaignImage == null)
            {
                return NotFound();
            }
            else
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;


                string filePath = Path.Combine(wwwRootPath, campaignImage.ImageUrl.TrimStart('\\'));

                if (System.IO.File.Exists(filePath))
                {

                    System.IO.File.Delete(filePath);
                }

                _unitOfWork.CampaignImage.Remove(campaignImage);
                _unitOfWork.Save();
                TempData["success"] = "Image deleted successfully!";
                return RedirectToAction(nameof(Upsert), new { id = campaignId });
            }
        }










        public IActionResult GetAllCampaignCards()
        {
            IEnumerable<Campaign> campaigns = _unitOfWork.Campaign.GetAll(x => x.RaisedAmount < x.TargetAmount && x.ExpirationDate > DateOnly.FromDateTime(DateTime.Now.Date), includeProperties: "Category");

            foreach (var campaign in campaigns)
            {
                campaign.CampaignImages = _unitOfWork.CampaignImage.GetAll(x => x.CampaignId == campaign.Id).ToList();
            }
            return View("AllCampaignsCardsDisplay", campaigns);
        }



        public IActionResult Search(string searchString)
        {
            IEnumerable<Campaign> campaigns;
            if (User != null)
            {
                string userId = _userManager.GetUserId(User);

                campaigns = _unitOfWork.Campaign.GetAll(x => x.RaisedAmount < x.TargetAmount && x.ExpirationDate > DateOnly.FromDateTime(DateTime.Now.Date) && x.UserId != userId, includeProperties: "Category");
            }

            else
            {
                campaigns = _unitOfWork.Campaign.GetAll(x => x.RaisedAmount < x.TargetAmount && x.ExpirationDate > DateOnly.FromDateTime(DateTime.Now.Date), includeProperties: "Category");
            }


            if (!string.IsNullOrEmpty(searchString))
            {
                campaigns = campaigns.Where(c => c.Title.ToLower().Contains(searchString.ToLower(), StringComparison.OrdinalIgnoreCase));

            }
            foreach (var campaign in campaigns)
            {
                campaign.CampaignImages = _unitOfWork.CampaignImage.GetAll(x => x.CampaignId == campaign.Id).ToList();
            }
            //return View("AllCampaignsCardsDisplay", campaigns);

            return PartialView("_CampaignListPartial", campaigns);

        }































        #region APICALLS
        // All campaigns in Admin Dashboard
        [HttpGet]
        public IActionResult GetAllCampaigns()
        {
            IEnumerable<Campaign> campaigns = _unitOfWork.Campaign.GetAll(includeProperties: "Category");

            foreach (Campaign campaign in campaigns)
            {
                campaign.CampaignImages = _unitOfWork.CampaignImage.GetAll(x => x.CampaignId == campaign.Id).ToList();
            }

            return Json(new { data = campaigns });
        }






        // All Campaign Cards for Display Page

        public IActionResult AllCampaigns()
        {
            IEnumerable<Campaign> campaigns;
            if (User != null)
            {
                string userId = _userManager.GetUserId(User);

                campaigns = _unitOfWork.Campaign.GetAll(x => x.RaisedAmount < x.TargetAmount && x.ExpirationDate > DateOnly.FromDateTime(DateTime.Now.Date)&& x.UserId != userId, includeProperties: "Category");
            }

            else
            {
                campaigns = _unitOfWork.Campaign.GetAll(x => x.RaisedAmount < x.TargetAmount && x.ExpirationDate > DateOnly.FromDateTime(DateTime.Now.Date), includeProperties: "Category");
            }

            foreach (Campaign campaign in campaigns)
            {
                campaign.CampaignImages = _unitOfWork.CampaignImage.GetAll(x => x.CampaignId == campaign.Id).ToList();
            }

            return PartialView("_CampaignListPartial", campaigns);
        }



        [Authorize]
        public IActionResult YourCampaigns()
        {

            string userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return RedirectToPage("/Identity/Account/Login");
            }

            IEnumerable<Campaign> campaigns = _unitOfWork.Campaign.GetAll(x => x.RaisedAmount < x.TargetAmount && x.ExpirationDate > DateOnly.FromDateTime(DateTime.Now.Date) && x.UserId == userId, "Category");

            foreach (Campaign campaign in campaigns)
            {
                campaign.CampaignImages = _unitOfWork.CampaignImage.GetAll(x => x.CampaignId == campaign.Id).ToList();
            }

            // Pass userId to partial view
            ViewData["CurrentUserId"] = userId;

            return PartialView("_CampaignListPartial", campaigns);

        }





        [HttpDelete]
        public IActionResult Delete(int id)
        {

            Campaign campaign = _unitOfWork.Campaign.Get(x => x.Id == id);

            if (campaign == null)
            {
                return Json(new { success = false, message = "Campaign Not Found." });
            }

            string wwwRootPath = _webHostEnvironment.WebRootPath;

            string productPath = @"images\campaign\campaign-" + id;

            string finalPath = Path.Combine(wwwRootPath, productPath);

            if (Directory.Exists(finalPath))
            {
                string[] files = Directory.GetFiles(finalPath);

                foreach (string file in files)
                {
                    System.IO.File.Delete(file);
                }

                Directory.Delete(finalPath);
            }


            _unitOfWork.Campaign.Remove(campaign);
            _unitOfWork.Save();




            return Json(new { success = true, message = "Campaign Deleted Successfully!" });
        }


        #endregion
    }





}

