using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FYP.DataAccess.Data;
using FYP.Models;
using FYP.DataAccess.Repository.IRepository;

namespace FYP.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RewardsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public RewardsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //// GET: Admin/Rewards
        //public async Task<IActionResult> Index()
        //{
        //    var applicationDbContext = _context.Rewards.Include(r => r.Campaign);
        //    return View(await applicationDbContext.ToListAsync());
        //}

        //// GET: Admin/Rewards/Details/5
        //public async Task<IActionResult> Details(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var reward = await _context.Rewards
        //        .Include(r => r.Campaign)
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (reward == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(reward);
        //}

        // GET: Admin/Rewards/Create
        public IActionResult Create(int campaignId)
        {
            Reward reward = new Reward()
            {
                CampaignId = campaignId
            };
            return View(reward);
        }

        // POST: Admin/Rewards/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reward reward)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Rewards.Add(reward);
                _unitOfWork.Save();
                TempData["success"] = "Reward created successfully";
                return RedirectToAction("Create", new { campaignId = reward.CampaignId });
            }
            return View();
        }

        //// GET: Admin/Rewards/Edit/5
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var reward = await _context.Rewards.FindAsync(id);
        //    if (reward == null)
        //    {
        //        return NotFound();
        //    }
        //    ViewData["CampaignId"] = new SelectList(_context.Campaigns, "Id", "Title", reward.CampaignId);
        //    return View(reward);
        //}

        //// POST: Admin/Rewards/Edit/5
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,RewardAmount,CampaignId")] Reward reward)
        //{
        //    if (id != reward.Id)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(reward);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!RewardExists(reward.Id))
        //            {
        //                return NotFound();
        //            }
        //            else
        //            {
        //                throw;
        //            }
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }
        //    ViewData["CampaignId"] = new SelectList(_context.Campaigns, "Id", "Title", reward.CampaignId);
        //    return View(reward);
        //}

        //// GET: Admin/Rewards/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var reward = await _context.Rewards
        //        .Include(r => r.Campaign)
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (reward == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(reward);
        //}

        //// POST: Admin/Rewards/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var reward = await _context.Rewards.FindAsync(id);
        //    if (reward != null)
        //    {
        //        _context.Rewards.Remove(reward);
        //    }

        //    await _context.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}

        //private bool RewardExists(int id)
        //{
        //    return _context.Rewards.Any(e => e.Id == id);
        //}
    }
}
