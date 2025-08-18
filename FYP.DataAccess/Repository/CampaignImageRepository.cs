using FYP.DataAccess.Data;
using FYP.DataAccess.Repository.IRepository;
using FYP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FYP.DataAccess.Repository
{
    public class CampaignImageRepository : Repository<CampaignImage>, ICampaignImageRepository
    {
        private readonly ApplicationDbContext _db;

        public CampaignImageRepository(ApplicationDbContext db) : base(db)
        {
            this._db = db;
        }

        public void Update(CampaignImage campaignImage)
        {
            _db.CampaignImages.Update(campaignImage);
        }
    }
}
