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
    public class RewardsRepository : Repository<Reward>, IRewardsRepository
    {
        private readonly ApplicationDbContext _db;

        public RewardsRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(Reward rewards)
        {
            _db.Rewards.Update(rewards);
        }
    }
}
