using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYP.Models.ViewModels
{
    public class CampaignRewardVM
    {
        public Campaign Campaign { get; set; }

        public List<Reward> Rewards { get; set; }
    }
}
