using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NSCToday.Models
{
    public class ExternalEmail
    {
        public int ExternalEmailID { get; set; }

        [Required]
        [Display(Name = "Email Address (Required)")]
        [EmailAddress]
        public string EmailAddress { get; set; }

        [Display(Name = "First Name (Optional)")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name (Optional)")]
        public string LastName { get; set; }
        
    }
}