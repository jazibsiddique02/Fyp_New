using FYP.DataAccess.Data;
using FYP.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYP.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;

        public ICategoryRepository Category { get; private set; }

        public ICampaignRepository Campaign { get; private set; }

        public ICampaignImageRepository CampaignImage { get; private set; }

        public IRewardsRepository Rewards { get; private set; }

        public IApplicationUserRepository ApplicationUser { get; private set; }

        public IChatRepository ChatRepository { get; private set; }

        public IPaymentRepository PaymentRepository { get; private set; }

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Category = new CategoryRepository(_db);
            Campaign = new CampaignRepository(_db);

            CampaignImage = new CampaignImageRepository(_db);

            Rewards = new RewardsRepository(_db);

            ApplicationUser = new ApplicationUserRepository(_db);

            ChatRepository = new ChatRepository(_db);

            PaymentRepository = new PaymentRepository(_db);
        }
        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
