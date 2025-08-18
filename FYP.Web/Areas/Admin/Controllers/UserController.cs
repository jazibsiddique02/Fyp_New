using FYP.DataAccess.Repository.IRepository;
using FYP.Models;
using FYP.Models.ViewModels;
using FYP.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FYP.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = StaticDetails.Role_Admin)]
    public class UserController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Customer/Company
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult RoleManagement(string userId)
        {
            RoleManagementVM roleManagementVM = new();

            roleManagementVM.ApplicationUser = _unitOfWork.ApplicationUser.Get(x => x.Id == userId);


            roleManagementVM.OldRole = _userManager.GetRolesAsync(roleManagementVM.ApplicationUser).GetAwaiter().GetResult().FirstOrDefault();


            roleManagementVM.RoleList = _roleManager.Roles.Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Name
            });






            return View("RoleManagement", roleManagementVM);
        }



        [HttpPost]
        public IActionResult RoleManagement(RoleManagementVM roleManagementVM)
        {



            var userFromDb = _unitOfWork.ApplicationUser.GetAll().FirstOrDefault(x => x.Id == roleManagementVM.ApplicationUser.Id);

            var roleFromDb = _userManager.GetRolesAsync(userFromDb).GetAwaiter().GetResult().FirstOrDefault();


            _userManager.RemoveFromRoleAsync(userFromDb, roleFromDb).GetAwaiter().GetResult();

            _userManager.AddToRoleAsync(userFromDb, roleManagementVM.OldRole).GetAwaiter().GetResult();

            return RedirectToAction("Index");







        }








        #region APICALLS

        [HttpGet]
        public IActionResult GetAll()
        {
            List<ApplicationUser> users = _unitOfWork.ApplicationUser.GetAll().ToList();



            foreach (var user in users)
            {

                user.Role = _userManager.GetRolesAsync(user).GetAwaiter().GetResult().FirstOrDefault();

            }
            return Json(new { data = users });
        }


        [HttpPost]
        public IActionResult LockUnlock([FromBody] string id)
        {

            ApplicationUser user = _unitOfWork.ApplicationUser.Get(x => x.Id == id);

            if (user == null)
            {
                return Json(new { success = false, message = "Error while locking/unlocking user" });
            }


            if (user.LockoutEnd != null && user.LockoutEnd > DateTime.Now)
            {
                // user is locked and we have to unlock the user.
                user.LockoutEnd = DateTime.Now;
            }
            else
            {
                // user is not locked and we have to lock the user
                user.LockoutEnd = DateTime.Now.AddYears(1000); // Locking the user for 1000 years.
            }
            _unitOfWork.Save();

            return Json(new { success = true, message = "Lock/Unlock Successful." });
        }



        #endregion
    }
}
