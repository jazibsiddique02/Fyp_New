using FYP.Models.DataAnnotations;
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
    public class Campaign
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }


        [FutureDate(ErrorMessage = "Date must be some date in the future")]
        public DateOnly ExpirationDate { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Contribution amount cannot be less than or equal to 0 and greater than or equal to 10000")]
        [LessThan("TargetAmount", ErrorMessage = "Contribution Amount Cannot Be Greater Than Target Amount")]
        public double ContributionAmount { get; set; }

        [Required]
        [Display(Name = "Target Amount")]
        [Range(100,double.MaxValue,ErrorMessage ="Target amount cannot be less than or equal to hundred")]
        public double TargetAmount { get; set; }

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Raised amount cannot be less than or equal to 1")]
        [Display(Name = "Raised Amount")]
        [LessThan("TargetAmount",ErrorMessage ="Raised Amount Cannot Be Greater Than Target Amount")]
        public double RaisedAmount { get; set; }

        [Display(Name ="Category")]
        public int CategoryId { get; set; }


        [ValidateNever]
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

        [ValidateNever]
        public List<CampaignImage> CampaignImages { get; set; }


        public string? UserId { get; set; }

        [ValidateNever]
        [ForeignKey("UserId")]
        public ApplicationUser ApplicationUser { get; set; }
    }
}
