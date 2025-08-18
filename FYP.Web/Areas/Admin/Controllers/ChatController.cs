using FYP.DataAccess.Repository.IRepository;
using FYP.Models;
using FYP.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FYP.Web.Areas.Admin.Controllers
{
    [Area(StaticDetails.Role_Admin)]
    public class ChatController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public ChatController(UserManager<IdentityUser> userManager,IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        // Get comments for a campaign
        [HttpGet]
        public IActionResult GetComments(int campaignId)
        {
           



            var comments = _unitOfWork.ChatRepository.GetAll(x => x.campaign_id == campaignId, "User").Select(x => new
            {
                x.Id,
                x.message_text,
                x.created_at,
                userName = x.User.Name
            }).ToList();


            return Json(comments);
        }

        // Add a new comment
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddComment(int campaignId, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return BadRequest("Message cannot be empty.");

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();



            var chat = new Chat
            {
                campaign_id = campaignId,
                user_id = user.Id,
                message_text = message,
                created_at = DateTime.Now,
            };

            _unitOfWork.ChatRepository.Add(chat);
            _unitOfWork.Save();

            return Ok(new
            {
                chat.Id,
                chat.message_text,
                chat.created_at,
                userName = user.UserName
            });
        }
    }

}
