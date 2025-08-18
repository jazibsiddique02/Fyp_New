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

    public class Chat
    {
        public int Id { get; set; }

        [Required]
        
        public int campaign_id { get; set; }

        [Required]
        public string user_id { get; set; } // IdentityUser.Id is a string

        [Required]
        public string message_text { get; set; }

        [Required]
        public DateTime created_at { get; set; } = DateTime.UtcNow;





        // Navigation properties

        [ForeignKey("campaign_id")]
        [ValidateNever]
        public  Campaign Campaign { get; set; }

        [ForeignKey("user_id")]
        [ValidateNever]
        public virtual ApplicationUser User { get; set; }
    }
}

