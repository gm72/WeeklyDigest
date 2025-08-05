using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NSCToday.Models
{
    public class Category
    {
        public int CategoryID { get; set; }

        [Required]
        [Display(Name = "Name of Category")]
        public string Item { get; set; }
        //public IEnumerable<Category> Categories { get; set; }

        [Required]
        [Display(Name = "Approver")]
        public string Approver { get; set; }

        public virtual ICollection<Announcement> Announcements { get; set; }
    }
}