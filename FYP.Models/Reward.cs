using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYP.Models
{
    public class Reward
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public double RewardAmount { get; set; }

        public int CampaignId { get; set; }

        [ForeignKey("CampaignId")]
        [ValidateNever]
        public Campaign Campaign { get; set; }
    }
}
