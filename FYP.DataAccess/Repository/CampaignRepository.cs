using FYP.DataAccess.Data;
using FYP.DataAccess.Repository.IRepository;
using FYP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYP.DataAccess.Repository
{
    public class CampaignRepository : Repository<Campaign>, ICampaignRepository
    {
        private readonly ApplicationDbContext _db;

        public CampaignRepository(ApplicationDbContext db) : base(db)
        {
            this._db = db;
        }
        public void Update(Campaign campaign)
        {
            Campaign campaignFromDb = _db.Campaigns.Find(campaign.Id);
            if (campaignFromDb != null)
            {

                campaignFromDb.Title = campaign.Title;
                campaignFromDb.Description = campaign.Description;
                campaignFromDb.ExpirationDate = campaign.ExpirationDate;
                campaignFromDb.CategoryId = campaign.CategoryId;
                campaignFromDb.CampaignImages = campaign.CampaignImages;
                campaignFromDb.ContributionAmount = campaign.ContributionAmount;
                campaignFromDb.RaisedAmount = campaign.RaisedAmount;
                campaignFromDb.TargetAmount = campaign.TargetAmount;



            }
        }
    }
}
