using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc;

namespace NSCToday.Models
{
    public class Announcement
    {
        public int ID { get; set; }

        [Required]
        [ForeignKey("Category")]
        [Display(Name = "Category")]
        public int CategoryID { get; set; }

        public string UserId { get; set; }

        [Display(Name = "Announcement Title")]
        [Required]
        public string EventName { get; set; }

        [Display(Name = "Please choose the Monday of the Week for which you want this posted")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime DayPosted { get; set; }
        
        [Display(Name = "Announcement Content", Description = "Note: If you are uploading and inserting images, be sure it fits inside the window for proper display.")]
        [DataType(DataType.Html)]
        [Required]
        [AllowHtml]
        public string AnnouncementContent { get; set; }

        [Required]
        [Display(Name = "Digest Email Briefing")]
        [DataType(DataType.MultilineText)]
        public string MoreInfo { get; set; }

        public bool Approved { get; set; }

        public string Approver { get; set; }

        public virtual ApplicationUser User { get; set; }

        public virtual Category Category { get; set; }
        
        public bool Students { get; set; }

        public bool Staff { get; set; }

        public int Views { get; set; }

        [DataType(DataType.MultilineText)]
        public string linkUrl1 { get; set; }

        [DataType(DataType.MultilineText)]
        public string linkDescription1 { get; set; }

        [DataType(DataType.MultilineText)]
        public string linkUrl2 { get; set; }

        [DataType(DataType.MultilineText)]
        public string linkDescription2 { get; set; }

        [DataType(DataType.MultilineText)]
        public string linkUrl3 { get; set; }

        [DataType(DataType.MultilineText)]
        public string linkDescription3 { get; set; }

    }

   


}
