using System.Web.Mvc;

namespace NSCToday.Controllers
{
    public class ErrorPageController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        // GET: ErrorPage
        public ActionResult Oops()
        {
            //Response.StatusCode = id;

            return View();
        }

        public ActionResult Unauthorized()
        {
            //Response.StatusCode = id;

            return View();
        }
    }
}