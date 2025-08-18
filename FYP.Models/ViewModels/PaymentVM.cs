using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYP.Models.ViewModels
{
    public class PaymentVM
    {
        public Campaign Campaign { get; set; }

        public double Amount { get; set; }

        public ApplicationUser User { get; set; }

        public int? RewardId { get; set; }
    }
}
