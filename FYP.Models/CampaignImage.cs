using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FYP.Models
{
    public class CampaignImage
    {

        public int Id { get; set; }

        [Required]
        public string ImageUrl { get; set; }

        public int CampaignId { get; set; }

        [ValidateNever]
        [ForeignKey("CampaignId")]
        [JsonIgnore]
        public Campaign Campaign { get; set; }
    }
}