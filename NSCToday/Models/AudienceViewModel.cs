using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NSCToday.Models
{
    public class AudienceViewModel
    {
        public IEnumerable<SelectListItem> Audience { get; set; }
        public IEnumerable<string> SelectedAudience { get; set; }
    }
}