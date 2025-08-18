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
    public class Payment
    {
  
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }  // FK to AspNetUsers (ApplicationUser.Id)

        [Required]      
        public int CampaignId { get; set; }

        
        public int? RewardId { get; set; }  // Optional rewardId or contribution amount

        [Required]
        public double Amount { get; set; }  // Contribution amount or reward amount

        [Required]
        public string PaymentMethod { get; set; } // e.g. 'FakeCard', 'CreditCard'

        //[Required]
        //public string transaction_id { get; set; } // Unique ID (gateway or generated)



        // when a user tries to make payment, this is generated.
        public string? SessionId { get; set; }

        // when a payment is successful,this id is genereated.
        public string? PaymentIntentId { get; set; }  // unique id from Stripe



        public string? Status { get; set; } // e.g., 'Success', 'Failed', 'Pending'

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties


        [ForeignKey("UserId")]
        [ValidateNever]
        public ApplicationUser User { get; set; }

        [ValidateNever]
        [ForeignKey("CampaignId")]
        public Campaign Campaign { get; set; }

        [ValidateNever]
        [ForeignKey("RewardId")]
        public Reward Reward { get; set; }
    }
}
