using Microsoft.AspNet.Identity;
using NSCToday.App_Start;
using NSCToday.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Web.Mvc;

namespace Digest.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        [AllowAnonymous]
        public ActionResult Index()
        {
            if (Request.IsAuthenticated)
            {
                var id = User.Identity.GetUserId();
                ApplicationUser applicationUser = db.Users.Find(id);
                if (applicationUser != null)
                    Session["Name"] = applicationUser.FirstName;
                //Session["AccessLevel"] = applicationUser.AccessLevel;
            }

            //if (User.IsInRole("Admin"))
            //{
            //    TempData["Message"] = "Hello Admin!";
            //}
            //else
            //{
            //    TempData["Message"] = "Hello User!";
            //}

            //using (var context = new ApplicationDbContext())
            //{
            //    var roleStore = new RoleStore<IdentityRole>(context);
            //    var roleManager = new RoleManager<IdentityRole>(roleStore);

            //    roleManager.Create(new IdentityRole("Admin"));

            //    var userStore = new UserStore<ApplicationUser>(context);
            //    var userManager = new UserManager<ApplicationUser>(userStore);

            //    var user = userManager.FindByEmail("george.markarian@nevadastate.edu");
            //    userManager.AddToRole(user.Id, "Admin");
            //    context.SaveChanges();
            //}

            return View();
        }

        public ActionResult Chat()
        {
            return View();
        }

        public ActionResult LiveHelp()
        {
            return View();
        }

        public ActionResult AddToCalendar(string downloadFileName, int eventId)
        {
            var demoEvent = db.Announcements.Single(getEvent => getEvent.ID == eventId);

            var htmlDecoded = Server.HtmlDecode(demoEvent.AnnouncementContent);

            ContentType mimeType = new System.Net.Mime.ContentType("text/calendar");

            ContentType htmlType = new ContentType("text/html");

            StringBuilder sw = new System.Text.StringBuilder();

            mimeType.Parameters.Add("method", "REQUEST");

            sw.AppendLine("BEGIN:VCALENDAR");

            sw.AppendLine("VERSION:2.0");

            sw.AppendLine("PRODID:Digest1.0");

            sw.AppendLine("BEGIN:VEVENT");

            sw.AppendLine(string.Format("DTSTART:{0:yyyyMMdd}", demoEvent.DayPosted));

            sw.AppendLine(string.Format("X-ALT-DESC;FMTTYPE=text/html:{0}", htmlDecoded));

            sw.AppendLine("URL:https://webapps.nevadastate.edu/digest");

            sw.AppendLine(string.Format("DTSTAMP:{0:yyyyMMdd}", DateTime.Now));

            sw.AppendLine("UID:" + string.Concat("Nevada State Weekly Digest Event"));

            sw.AppendLine(string.Format("CREATED:{0:yyyyMMdd}", DateTime.Now));

            sw.AppendLine("DESCRIPTION:" + htmlDecoded);

            sw.AppendLine("LOCATION:" + "Nevada State University");

            sw.AppendLine("SUMMARY;LANGUAGE=en-us:" + demoEvent.MoreInfo);

            sw.AppendLine("END:VEVENT");

            sw.AppendLine("END:VCALENDAR");

            string digestInfo = Convert.ToString(sw);

            var bytes = Encoding.UTF8.GetBytes(digestInfo);

            return this.File(bytes, "text/calendar", downloadFileName);
        }

        //public ActionResult AddToCalendar(string downloadFileName, int eventId)
        //{
        //    var demoEvent = db.Announcements.Single(getEvent => getEvent.ID == eventId);

        //    var htmlDecoded = Server.HtmlDecode(demoEvent.AnnouncementContent);

        //    ContentType mimeType = new System.Net.Mime.ContentType("text/calendar");

        //    ContentType htmlType = new ContentType("text/html");

        //    StringBuilder sw = new System.Text.StringBuilder();

        //    mimeType.Parameters.Add("method", "REQUEST");

        //    sw.AppendLine("BEGIN:VCALENDAR");

        //    sw.AppendLine("VERSION:2.0");

        //    sw.AppendLine("METHOD:REQUEST");

        //    //sw.AppendLine("BEGIN:VTIMEZONE");

        //    //sw.AppendLine("TZID:US/Eastern");

        //    //sw.AppendLine("BEGIN:STANDARD");

        //    //sw.AppendLine("DTSTART:20071104T020000");

        //    //sw.AppendLine("RRULE:FREQ=YEARLY;BYDAY=1SU;BYMONTH=11");

        //    //sw.AppendLine("TZOFFSETFROM:-0400");

        //    //sw.AppendLine("TZOFFSETTO:-0500");

        //    //sw.AppendLine("TZNAME:EST");

        //    //sw.AppendLine("END:STANDARD");

        //    //sw.AppendLine("BEGIN:DAYLIGHT");

        //    sw.AppendLine(string.Format("DTSTART:{0:yyyyMMdd}", demoEvent.DayPosted));

        //    //sw.AppendLine("RRULE:FREQ=YEARLY;BYDAY=2SU;BYMONTH=3");

        //    //sw.AppendLine("TZOFFSETFROM:-0500");

        //    //sw.AppendLine("TZOFFSETTO:-0400");

        //    //sw.AppendLine("TZNAME:EDT");

        //    //sw.AppendLine("END:DAYLIGHT");

        //    //sw.AppendLine("END:VTIMEZONE");

        //    sw.AppendLine("BEGIN:VEVENT");

        //    //sw.AppendFormat("ATTENDEE;CN={0};ROLE=REQ-PARTICIPANT;EXPECT=REQUIRE;RSVP=TRUE:MAILTO:{1}\r\n", "bkm003", "bkm003@capitalone.com");

        //    sw.AppendLine("CLASS:PUBLIC");

        //    sw.AppendLine(string.Format("DTEND:{0:yyyyMMdd}", demoEvent.DayPosted));

        //    sw.AppendLine(string.Format("DTSTAMP:{0:yyyyMMdd}", DateTime.Now));

        //    //sw.AppendLine(string.Format("DTSTART:{0:yyyyMMddTHHmmssZ}", DateTime.Now.AddHours(19.5)));

        //    sw.AppendLine(string.Format("X-ALT-DESC;FMTTYPE=text/html:{0}", htmlDecoded));

        //    sw.AppendLine("ORGANIZER;CN=\"'" + "Nevada State Weekly Digest Event" + "'\":mailto:" + "digest@nevadastate.edu");

        //    sw.AppendLine("SEQUENCE:0");

        //    sw.AppendLine("UID:" + string.Concat("Nevada State Weekly Digest Event"));

        //    sw.AppendLine("LOCATION:" + "Nevada State College");

        //    sw.AppendLine("SUMMARY;LANGUAGE=en-us:" + demoEvent.MoreInfo);

        //    //sw.AppendLine("BEGIN:VALARM");

        //    //sw.AppendLine("TRIGGER:-PT720M");

        //    //sw.AppendLine("ACTION:DISPLAY");

        //    //sw.AppendLine("DESCRIPTION:Reminder");

        //    //sw.AppendLine("END:VALARM");

        //    sw.AppendLine("END:VEVENT");

        //    sw.AppendLine("END:VCALENDAR");

        //    string digestInfo = Convert.ToString(sw);

        //    var bytes = Encoding.UTF8.GetBytes(digestInfo);

        //    return this.File(bytes, "text/calendar", downloadFileName);

        //}

        [AllowAnonymous]
        public ActionResult Digest(int key)
        {
            var configKey = Convert.ToInt32(ConfigurationManager.AppSettings["DigestKey"]);
            if (key != configKey)
            {
                return RedirectToAction("Unauthorized", "ErrorPage");
            }

            List<ApplicationUser> validSubscriptions = db.Users.Where(a => a.Subscription == true).ToList();

            DateTime now = DateTime.Now;
            //Modify date below if needed to match announcement dates
            //DateTime now = DateTime.Now.AddDays(-1);

            string nowFormatted = now.ToString("MM/dd/yyyy");
            DateTime nn = Convert.ToDateTime(nowFormatted);

            string digestDate = now.ToString("dddd MMMM dd, yyyy");
            int dayOfWeek = Convert.ToInt32(now.DayOfWeek);
            int dayOfMonth = Convert.ToInt32(now.Day);

            DateTime dayPostedTo = nn;

            List<Announcement> events = db.Announcements.Where(a => a.Approved == true && a.DayPosted == dayPostedTo).OrderBy(a => a.CategoryID).ToList();

            if (events.Count > 0)
            {
                try
                {
                    string newSubject = "Nevada State Weekly Digest";
                    string newBody = string.Empty;
                    string fromAddress = "marketing@nevadastate.edu";

                    newBody = "<table cellpadding='0' cellspacing='0' width='100%' border='0'>" +
                                    "<tr> " +
                                    "<td align='center' style='padding: 10px;'> " +
                                     "<table cellpadding='0' cellspacing='0'> " +
                                        "<tr> " +
                                           "<td bgcolor='#FFF' align='center' style='padding: 10px;'> " +
                                              "<table cellpadding='0' cellspacing='0' border='1px' bordercolor='#000' style='border:1px solid #000'; max-width: 500px;> " +
                                              "<tr> " +
                                               "<td style='text-align:center; margin-left:auto: margin-right:auto; display:block; background-color:#FFF;'> " +
                                                "<table cellspacing='0' cellpadding='0'> " +
                                                 "<tr> " +
                                                 "<td style='text-align: center;'><img draggable='false' height='auto' src='https://web.nevadastate.edu/fa/NS-Tx-300x70.png' alt='' width='300' style='max-width: 100%; width: auto; height: auto;'></td>'" +
                                                    //"<td valign='top' style='padding: 20px; text-align:center; margin-left:auto: margin-right:auto; display:block;'> " +
                                                    //"<center><img src='https://web.nevadastate.edu/fa/NS-Tx-300x70.png' class='img-responsive'></center></td>" +
                                                    "<td></td></tr> " +
                                                      "<tr> " +
                                                       "<td> " +
                                                       "<table cellspacing='0' cellpadding='25' style='font-family:Candara; color: #101820;'> " +
                                                        "<tr> " +
                                                            "<td align='center' style='font-size: 22px; padding: 0px;'> " +
                                                                "<div style='font-size: 18px; background-color:#FFF;'> " +
                                                                    "Here is your Nevada State University<br />Weekly Digest for<br />" + digestDate +
                                                                "</div>" +
                                                            "</td>" +
                                                            "</tr>";
                    foreach (var item in events)
                    {
                        newBody = newBody + "<tr> " +
                           "<td bgcolor='#FFF' align='center' class='section-padding'> " +
                                "<table border='0' cellpadding='0' cellspacing='0' width='100%' style='font-family:Candara; color: #101820; padding-bottom: 0px; max-width: 500px;' class='responsive-table'> " +
                                    "<tr> " +
                                        "<td align='center' height='100%' valign='top' width='100%'> " +
                                            "<div style='display:inline-block; margin: 0 -2px; max-width:385px; vertical-align:top; width:100%;' class='alert alert-info'> " +
                                            "<a target='_parent' href=" + "http://webapps.nevadastate.edu/digest/announcement/display/" + item.ID + "> " + item.EventName + "</a> " +
                                                "<br /> " +
                                                "Posted in <span style='color:blue;'>" + item.Category.Item + "</span>" +
                                                "<br /> " +
                                                "<span style='font-weight:bold;'>" + item.MoreInfo + "</span>" +
                                            "</div> " +
                                        "</td> " +
                                    "</tr> " +
                                "</table> " +
                            "</td> " +
                        "</tr>";
                    }
                    newBody = newBody +
                   "</table>" +
                    "</td> " +
                     "</tr> " +
                      "<tr> " +
                       "<td align='center'> " +
                        "<table border='0' cellspacing='20' cellpadding='20'> " +
                         "<tr> " +
                          "<td align = 'center' style='padding: 10px;'> " +
                           "<table border='0' cellspacing='0' cellpadding='5'> " +
                            "<tr> " +
                             "<td align='center' style='border-radius: 3px;' bgcolor='#FFF'><a href = 'https://webapps.nevadastate.edu/digest/' target='_blank' style='font-size: 14px; font-family: Candara; color: #000; text-decoration: none; border-radius: 5px; padding: 10px; display: inline-block;'>Go to Nevada State Weekly Digest &rarr;</a></td> " +
                              "</tr> " +
                               "</table> " +
                                "</td> " +
                                "</tr> " +
                              "</table> " +
                     "</td> " +
                     "</tr> " +
                    "</table> " +
                "</td> " +
                "</tr> " +
                "</table> " +
                "</td> " +
                "</tr> " +
                "<tr> " +
                "<td bgcolor='#ffffff' align='center' style='padding: 20px 0px;'> " +
                "<table border = '0' cellspacing='0' cellpadding='0' align='center' style='max-width: 500px;' class='responsive-table'> " +
                "<tr> " +
                "<td align = 'center' style='font-size: 12px; line-height: 18px; font-family: Candara; color:#666666;'> " +
                        "Nevada State University | Weekly Digest " +
                        "<br /> " +
                "</td> " +
                            "</tr> " +
                        "</table> " +
                     "</td> " +
                "</tr> " +
                "</table> " +
                "</td> " +
                "</tr> " +
                "</table>";
                    //We will loop through emailAddresses here and send them
                    //Functions.SendMail(fromAddress, "george.markarian@nevadastate.edu", newSubject, newBody);

                    var emails = (from a in db.ExternalEmails
                                  select a).ToList();

                    foreach (var email in emails)
                    {

                        string myEmail = email.EmailAddress;
                        //string myEmail = "george.markarian@nevadastate.edu";
                        try
                        {
                            Functions.SendMail(fromAddress, myEmail, newSubject, newBody);
                        }
                        catch (Exception ex)
                        {
                            MailMessage errMsg = new MailMessage();
                            errMsg.To.Add(new MailAddress("george.markarian@nevadastate.edu"));
                            errMsg.From = new MailAddress("noreply@nevadastate.edu");
                            errMsg.Subject = "Error Sending Digest Email";
                            string body = ex.Message + " " + ex.InnerException + " Email Address Issue for: " + myEmail;
                            errMsg.Body = body;
                            SmtpClient smtp = new SmtpClient("smtp.nevadastate.edu");
                            smtp.Send(errMsg);
                            continue;
                        }
                    }

                }
                catch (Exception ex)
                {
                    ViewBag.Class = "alert alert-danger";
                    ViewBag.Message = ex.Message;
                }

            }

            TempData["Message"] = "Digest Sent Successfully!";

            //foreach (var subscription in validSubscriptions)
            //{
            //    //int groupID = GetGroupID(subscription.Username);

            //    DateTime dayPostedFrom = new DateTime();
            //    int frequency = Convert.ToInt32(subscription.Frequency);
            //    bool go = false;
            //    if (frequency == 0) //Daily
            //    {
            //        dayPostedFrom = nn.AddDays(-1);
            //        go = true;
            //    }
            //    else if (frequency == 1 && dayOfWeek == 1) //Weekly on Monday
            //    {
            //        dayPostedFrom = nn.AddDays(-7);
            //        go = true;
            //    }

            //    DateTime dayPostedTo = nn;

            //    if (go)
            //    {
            //        List<Announcement> events = db.Announcements.Where(a => a.Approved == true && (a.DayPosted >= dayPostedFrom && a.DayPosted <= dayPostedTo)).OrderByDescending(a => a.DayPosted).ToList();
            //        //ViewBag.groupid = groupID;
            //        ViewBag.dayPostedFrom = dayPostedFrom;
            //        ViewBag.dayPostedTo = dayPostedTo;
            //        ViewData["digestEvents"] = events;
            //        if (events.Count > 0)
            //        {
            //            dynamic emailAdmin = new Email("Digest");
            //            emailAdmin.Subject = "NSC Nevada State Weekly Digest | " + digestDate;
            //            emailAdmin.Type = "Digest";
            //            emailAdmin.Frequency = frequency;
            //            emailAdmin.DigestDate = digestDate;
            //            emailAdmin.DigestDateFrom = dayPostedFrom.ToString("MM/dd/yyyy");
            //            emailAdmin.DigestDateTo = dayPostedTo.ToString("MM/dd/yyyy");
            //            emailAdmin.UnsubsribeID = subscription.Id;
            //            //emailAdmin.To = subscription.Email;
            //            emailAdmin.To = "george.markarian@nevadastate.edu";
            //            emailAdmin.FirstName = subscription.FirstName;
            //            emailAdmin.DigestContent = events;
            //            emailAdmin.Send();
            //        }
            //        else
            //        {
            //            //no emails on sat (6) or sun (0)
            //            if (dayOfWeek != 6 || dayOfWeek != 0)
            //            {
            //                dynamic emailAdmin = new Email("NoPosts");
            //                emailAdmin.Subject = "Nevada State Weekly Digest | No Posts for " + digestDate;
            //                emailAdmin.To = subscription.Email;
            //                emailAdmin.FirstName = subscription.FirstName;
            //                emailAdmin.Send();
            //            }
            //        }

            //        TempData["Message"] = "Digest Sent Successfully!";
            //    }
            //}

            return View("Index");
        }

        public string msg = "Initializing and Preparing...";
        public int count = 100;

        public JsonResult LongRunningProcess()
        {
            //THIS COULD BE SOME LIST OF DATA
            //int itemsCount = 100;

            //for (int i = 0; i <= itemsCount; i++)
            //{
            //    //SIMULATING SOME TASK
            //    Thread.Sleep(500);

            //    //CALLING A FUNCTION THAT CALCULATES PERCENTAGE AND SENDS THE DATA TO THE CLIENT
            //    Functions.SendProgress("Process in progress...", i, itemsCount);
            //}

            int itemsCount = 25;

            for (int i = 0; i <= itemsCount; i++)
            {
                //SIMULATING SOME TASK
                Thread.Sleep(50);

                //CALLING A FUNCTION THAT CALCULATES PERCENTAGE AND SENDS THE DATA TO THE CLIENT
                Functions.SendProgress("Logging you out...", i, itemsCount);
            }
            //Functions.SendProgress("Logging you out...", 50, 100, User.Identity.Name);
            //Thread.Sleep(2000);
            //AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            //Functions.SendProgress("See you again soon!", 90, 100, User.Identity.Name);
            //Thread.Sleep(2000);
            //Functions.SendProgress("Done!", 100, 100, User.Identity.Name);
            TempData["Message"] = "You have been logged out successfully";

            //for (int x = 0; x <= count; x++)
            //{
            //    // delay the process for see things clearly
            //    Thread.Sleep(100);

            //    if (x == 20)
            //        Functions.SendProgress("Please Wait...", x, count, User.Identity.Name);

            //    else if (x == 40)
            //        Functions.SendProgress("Logging In...", x, count, User.Identity.Name);

            //    else if (x == 60)
            //        Functions.SendProgress("Verifying Account...", x, count, User.Identity.Name);

            //    else if (x == 80)
            //        Functions.SendProgress("Setting Preferences...", x, count, User.Identity.Name);

            //    else if (x == 90)
            //        Functions.SendProgress("Finishing Up...", x, count, User.Identity.Name);

            //    else if (x == 100)
            //        Functions.SendProgress("Done!", x, count, User.Identity.Name);

            //}

            return Json("", JsonRequestBehavior.AllowGet);
        }
    }
}