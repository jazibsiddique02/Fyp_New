using FYP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYP.DataAccess.Repository.IRepository
{
    public interface ICampaignImageRepository : IRepository<CampaignImage>
    {
        void Update(CampaignImage campaignImage);
    }
}
