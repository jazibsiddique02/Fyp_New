using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYP.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category { get; }

        ICampaignRepository Campaign { get; }

        ICampaignImageRepository CampaignImage { get; }

        IRewardsRepository Rewards { get; }

        IApplicationUserRepository ApplicationUser { get; }

        IChatRepository ChatRepository { get; }

        IPaymentRepository PaymentRepository { get; }

        void Save();
    }
}
