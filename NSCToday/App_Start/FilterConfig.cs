using NSCToday.Models;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Microsoft.AspNet.Identity;

namespace NSCToday
{
   

    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }

    public class AdminAccessAttribute : ActionFilterAttribute
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var controllerName = (string) filterContext.RouteData.Values["controller"];
            var actionName = (string) filterContext.RouteData.Values["action"];
            var userLevel = 0;

            var id = HttpContext.Current.User.Identity.GetUserId();
            ApplicationUser applicationUser = db.Users.Find(id);
            var level = applicationUser.AccessLevel;

            if (id != null)
                userLevel = level;

            if (userLevel == 1 || userLevel == 2)
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary {{"controller","ErrorPage"},{"action","Unauthorized"}});
            }
        }
    }

    public class DenyLevelOneUserAccessAttribute : ActionFilterAttribute
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var controllerName = (string) filterContext.RouteData.Values["controller"];
            var actionName = (string) filterContext.RouteData.Values["action"];
            var userLevel = 0;

            var id = HttpContext.Current.User.Identity.GetUserId();
            ApplicationUser applicationUser = db.Users.Find(id);
            var level = applicationUser.AccessLevel;

            if (id != null)
                userLevel = level;

            if (userLevel == 1)
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary {{"controller","ErrorPage"},{"action","Unauthorized"}});
            }
        }
    }
}
