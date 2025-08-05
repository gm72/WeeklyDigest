using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using NSCToday.Models;
using PagedList;
using Postal;
using System.Data.Entity.Validation;
using Microsoft.AspNet.Identity;
using Kendo.Mvc.UI;
using System.IO;
using NSCToday.App_Start;
using System.Xml.Linq;
using System.Windows.Forms;
using HtmlAgilityPack;
using NSCToday.Migrations;

namespace NSCToday.Controllers
{
    [Authorize]
    public class AnnouncementController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        [Authorize(Roles = "Admin,Approver,SuperUser")]
        public ActionResult Index(string CategoryID, string sortOrder, string currentFilter, string searchString, int? page)
        {
            if (!Request.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { ReturnUrl = "Announcement/Index/" });
            }
            else
            {
                var uid = User.Identity.GetUserId();
                if (User.IsInRole("SuperUser"))
                {
                    List<SelectListItem> myCategories = new List<SelectListItem>();
                    myCategories.Add(new SelectListItem() { Text = "--Filter by Category--", Value = "" });
                    foreach (var cat in db.Categories)
                    {
                        myCategories.Add(new SelectListItem() { Text = cat.Item, Value = cat.CategoryID.ToString() });
                    }
                    ViewBag.categoryID = myCategories;
                }
                ApplicationUser applicationUserUid = db.Users.Find(uid);
                Session["Name"] = applicationUserUid.FirstName;
            }

            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParam = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.EmailSortParam = String.IsNullOrEmpty(sortOrder) ? "email" : "";
            ViewBag.DateSortParm = sortOrder == "DayPosted" ? "date_desc" : "DayPosted";

            if (searchString != null)
                page = 1;
            else
                searchString = currentFilter;

            ViewBag.CurrentFilter = searchString;

            var id = User.Identity.GetUserId();
            ApplicationUser applicationUser = db.Users.Find(id);

            var announcements = from s in db.Announcements
                                select s;

            if (!User.IsInRole("SuperUser"))
            {
                var catID = db.Categories.Where(a => a.Approver == applicationUser.Email).Select(x => x.CategoryID).ToList();

                announcements = from b in db.Announcements
                                where catID.Contains(b.CategoryID)
                                select b;
            }

            if (!String.IsNullOrEmpty(searchString))
            {
                announcements = announcements.Where(s => s.EventName.Contains(searchString) || s.MoreInfo.Contains(searchString));
            }
            else if (CategoryID != null && CategoryID != "")
            {
                int currCatID = int.Parse(CategoryID);
                announcements = db.Announcements.Where(p => p.CategoryID == currCatID);
            }
            switch (sortOrder)
            {
                case "DayPosted":
                    announcements = announcements.OrderBy(s => s.DayPosted);
                    break;
                case "date_desc":
                    announcements = announcements.OrderByDescending(s => s.DayPosted);
                    break;
                default:
                    announcements = announcements.OrderByDescending(s => s.ID);
                    break;
            }

            int pageSize = 15;
            int pageNumber = (page ?? 1);
            return View(announcements.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Approve(int? id)
        {
            var uid = User.Identity.GetUserId();
            
            try
            {
                Announcement announcement = new Announcement();
                announcement = db.Announcements.Find(id);
                announcement.Approved = true;
                announcement.Approver = uid;
                db.Entry(announcement).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Message"] = "Announcement Approved";

                var userID = announcement.UserId;
                var submitter = (from c in db.Users where c.Id == userID select new { c.Email, c.FirstName }).Single();
                var thisSubmitter = submitter.Email;
                var thisName = submitter.FirstName;

                //send mail
                dynamic email = new Email("Approve");
                email.To = thisSubmitter;
                email.Subject = "Your Announcement Has Been Approved";
                email.AnnouncementName = announcement.EventName;
                email.PostedDate = announcement.DayPosted.ToShortDateString();
                email.FullName = thisName;
                email.Send();
            }
            catch (Exception e)
            {
                TempData["Message"] = e.Message;
            }

            return RedirectToAction("Index");
        }

        [AllowAnonymous]
        public ActionResult Display(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Announcement announcement = db.Announcements.Find(id);

            var currCount = announcement.Views;
            var newCount = currCount + 1;

            announcement.Views = newCount;
            db.SaveChanges();

            if (announcement == null)
            {
                return HttpNotFound();
            }
            return View(announcement);
        }

        // GET: Announcement/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Announcement announcement = db.Announcements.Find(id);

            //Get approver email
            var apprvr = db.Categories.Where(a => a.CategoryID == announcement.CategoryID).Select(x => x.Approver).Single();
            //Get approver ID based on approver Email
            var apprvrID = db.Users.Where(b => b.Email == apprvr).Select(b => b.UserName).Single();

            var submitter = (from users in db.Users
                             where users.Id == announcement.UserId
                             select users).FirstOrDefault();

            ViewBag.PostedBy = submitter.FirstName + " " + submitter.LastName;

            if (User.Identity.Name != apprvrID && User.Identity.Name != "5003796338")
            {
                TempData["Message"] = "You are not the designated approver for this announcement";
                return RedirectToAction("Index", "Announcement");
            }

            if (announcement == null)
            {
                return HttpNotFound();
            }
            return View(announcement);
        }

        public ActionResult Create()
        {
            if (Request.IsAuthenticated)
            {
                var id = User.Identity.GetUserId();
                List<SelectListItem> myCategories = new List<SelectListItem>();
                myCategories.Add(new SelectListItem() { Text = "--Select a Category--", Value = "-1" });
                foreach (var cat in db.Categories)
                {
                    myCategories.Add(new SelectListItem() { Text = cat.Item, Value = cat.CategoryID.ToString() });
                }
                ViewBag.categoryID = myCategories;
                //ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "Item");
                ApplicationUser applicationUser = db.Users.Find(id);
                Session["Name"] = applicationUser.FirstName;
                //Session["AccessLevel"] = applicationUser.AccessLevel;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,CategoryID,EventName,DayPosted,AnnouncementContent,MoreInfo,Approved,UserId,Students,Staff,linkUrl1,linkDescription1,linkUrl2,linkDescription2,linkUrl3,linkDescription3")] Announcement announcement)
        {
            //Functions.SendProgress("Verifying User Details...", 25, 100);
            //Thread.Sleep(1000);
            var id = User.Identity.GetUserId();

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(String.Empty, "Form is not valid");
                TempData["Message"] = "Form is not valid";
                return View(announcement);
            }

            //Functions.SendProgress("Checking Announcement Content...", 50, 100);
            //Thread.Sleep(1000);
            if (ModelState.IsValid)
            {
                //Functions.SendProgress("Submitting For Approval...", 75, 100);
                //Thread.Sleep(1000);
                try
                {
                    announcement.UserId = id;

                    if (announcement.linkUrl1 != null && announcement.linkDescription1 != null)
                        announcement.linkUrl1 = "<a href='" + announcement.linkUrl1 + "' style='text-decoration:underline; color:blue;' target='_blank'>" + announcement.linkDescription1 + "</a>";

                    if (announcement.linkUrl2 != null && announcement.linkDescription2 != null)
                        announcement.linkUrl2 = "<a href='" + announcement.linkUrl2 + "' style='text-decoration:underline; color:blue;' target='_blank'>" + announcement.linkDescription2 + "</a>";

                    if (announcement.linkUrl3 != null && announcement.linkDescription3 != null)
                        announcement.linkUrl3 = "<a href='" + announcement.linkUrl3 + "' style='text-decoration:underline; color:blue;' target='_blank'>" + announcement.linkDescription3 + "</a>";



                    //string tableTag = "This is the body and this is the <a href='http://cnn.com/'>";

                    //string decoded = WebUtility.HtmlDecode(announcement.AnnouncementContent);
                    //var doc = new HtmlAgilityPack.HtmlDocument();
                    //doc.LoadHtml(decoded);

                    //var anchor = doc.DocumentNode.SelectSingleNode("//a");
                    //if (anchor != null)
                    //{
                    //    string link = anchor.Attributes["href"].Value;
                    //    Console.WriteLine(link);
                    //}

                    //string decoded = WebUtility.HtmlDecode(announcement.AnnouncementContent);
                    //var doc = new HtmlAgilityPack.HtmlDocument();
                    //doc.LoadHtml(decoded);
                    //var textNodes = doc.DocumentNode.SelectNodes("//a");
                    //if (textNodes != null)
                    //    foreach (HtmlTextNode node in textNodes)
                    //        node.Text = node.Text.Replace("specialSearchWord", "<a class='special' href='http://mysite.com/search/specialSearchWord'>specialSearchWord</a>");


                    db.Announcements.Add(announcement);
                    db.SaveChanges();
                }
                catch (DbEntityValidationException e)
                {
                    foreach (var eve in e.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                            eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                                ve.PropertyName, ve.ErrorMessage);
                        }
                    }
                    throw;
                }

                //Thread.Sleep(1000);
                TempData["Message"] = "Thank you! Your announcement was submitted successfully. You will be notified by email of the status.";

                var submitter = (from c in db.Users where c.Id == id select new { c.Email, c.FirstName }).Single();
                var apprvr = (from c in db.Categories where c.CategoryID == announcement.CategoryID select new { c.Approver }).Single();

                var thisSubmitter = submitter.Email;
                var thisName = submitter.FirstName;
                var thisApprover = apprvr.Approver;

                Functions.SendProgress("Please Wait...", 90, 100);
                //try
                //{
                //    //send mail to submitter
                //    dynamic emailSubmitter = new Email("Received");
                //    emailSubmitter.To = thisSubmitter;
                //    emailSubmitter.Subject = "Your announcment has been sent for approval";
                //    emailSubmitter.FullName = thisName;
                //    emailSubmitter.AnnouncementName = announcement.EventName;
                //    emailSubmitter.Send();
                //}
                //catch (Exception ex)
                //{
                //    this.ModelState.AddModelError(string.Empty, ex.Message + ex.InnerException);
                //}

                try
                {
                    //send mail to admin/approver
                    dynamic emailAdmin = new Email("Announcement");
                    emailAdmin.To = thisApprover;
                    //emailAdmin.to = "george.markarian@nevadastate.edu";
                    emailAdmin.Subject = "New Announcement Requires Approval";
                    emailAdmin.FullName = "";
                    emailAdmin.Link = "http://webapps.nevadastate.edu/digest/announcement/details/" + announcement.ID;
                    emailAdmin.AnnouncementName = announcement.EventName;
                    emailAdmin.Send();
                }
                catch (Exception ex)
                {
                    this.ModelState.AddModelError(string.Empty, ex.Message + ex.InnerException);
                }
                List<SelectListItem> myCategories = new List<SelectListItem>();
                myCategories.Add(new SelectListItem() { Text = "--Select a Category--", Value = "-1" });
                foreach (var cat in db.Categories)
                {
                    myCategories.Add(new SelectListItem() { Text = cat.Item, Value = cat.CategoryID.ToString() });
                }
                ViewBag.categoryID = myCategories;
                //ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "Item", announcement.CategoryID);
                Functions.SendProgress("Announcement Submitted Successfully!", 99, 100);
                Functions.SendProgress("Done...", 100, 100);
                return RedirectToAction("Index", "Home");
            }

            return View(announcement);
        }

        // GET: Announcement/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Announcement announcement = db.Announcements.Find(id);
            if (announcement == null)
            {
                return HttpNotFound();
            }
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "Item", announcement.CategoryID);
            return View(announcement);
        }

        // POST: Announcement/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,CategoryID,EventName,DayPosted,AnnouncementContent,MoreInfo,Approved,UserId")] Announcement announcement)
        {
            var id = User.Identity.GetUserId();
            if (ModelState.IsValid)
            {
                announcement.UserId = id;
                db.Entry(announcement).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "Item", announcement.CategoryID);
            return View(announcement);
        }

        [AllowAnonymous]
        public ActionResult Digest(int page = 1, int pageSize = 10)

        {
            //var query = from a in db.Announcements
            //            join b in db.Categories on a.CategoryID equals b.CategoryID
            //            select new Announcement
            //            {
            //                ID = a.ID,
            //                CategoryID = a.CategoryID,
            //                EventName = a.EventName,
            //                DayPosted = a.DayPosted,
            //                AnnouncementContent = a.AnnouncementContent,
            //                MoreInfo = a.MoreInfo,
            //                Approved = a.Approved,
            //                UserId = a.UserId,
            //                Approver = a.Approver,
            //                CategoryName = b.Item
            //            };
            //List<Announcement> events = query.ToList();

            //var events = db.Announcements    // your starting point - table in the "from" statement
            //           .Join(db.Categories, // the source table of the inner join
            //              a => a.CategoryID,        // Select the primary key (the first part of the "on" clause in an sql "join" statement)
            //              b => b.CategoryID,   // Select the foreign key (the second part of the "on" clause)
            //              (a, b) => new {
            //                  ID = a.ID,
            //                  CategoryID = a.CategoryID,
            //                  EventName = a.EventName,
            //                  DayPosted = a.DayPosted,
            //                  AnnouncementContent = a.AnnouncementContent,
            //                  MoreInfo = a.MoreInfo,
            //                  Approved = a.Approved,
            //                  UserId = a.UserId,
            //                  Approver = a.Approver,
            //                  CategoryName = b.Item
            //              }) // selection
            //           .Where(a => a.Approved == true && a.DayPosted <= DateTime.Now).OrderByDescending(a => a.DayPosted).ToList();    // where statement

            var events = db.Announcements.Where(a => a.Approved == true && a.DayPosted <= DateTime.Now).OrderByDescending(a => a.DayPosted).ToList();

            //List<Announcement> events = db.Announcements.Where(a => a.Approved == true && a.DayPosted <= DateTime.Now).OrderByDescending(a => a.DayPosted).ToList();
            //List<Announcement> events = query;
            //PagedList <Announcement> model = new PagedList<Announcement>(events, page, pageSize);
            List<SelectListItem> myCategories = new List<SelectListItem>();
            myCategories.Add(new SelectListItem() { Text = "--Select a Category--", Value = "-1" });
            foreach (var cat in db.Categories)
            {
                myCategories.Add(new SelectListItem() { Text = cat.Item, Value = cat.CategoryID.ToString() });
            }
            //ViewBag.categoryID = new SelectList(db.Categories, "CategoryID", "Item");
            ViewBag.categoryID = myCategories;
            return View(events.ToPagedList(page, pageSize));
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Digest([Bind(Include = "startDate,endDate,title,categoryID")] DateFilter filter)
        {
            if (ModelState.IsValid)
            {
                var startDate = DateTime.Now;
                var endDate = DateTime.Now;

                List<Announcement> events = db.Announcements.Where(a => a.Approved == true && a.DayPosted <= DateTime.Now).OrderBy(a => a.DayPosted).ToList();

                //var items = from a in db.Announcements
                //           join b in db.Categories on a.CategoryID equals b.CategoryID
                //           where (a.CategoryID == b.CategoryID)
                //           select new { a.EventName, a.DayPosted, a.MoreInfo, Category = b.Item };

                //var query = from a in db.Announcements
                //            join b in db.Categories on a.CategoryID equals b.CategoryID
                //            select new AnnouncementViewModel
                //            {
                //                ID = a.ID,
                //                EventName = a.EventName,
                //                DayPosted = a.DayPosted,
                //                MoreInfo = a.MoreInfo,
                //                Category = b.Item.ToString(),
                //                AnnouncementContent = a.AnnouncementContent
                //            };
                //List<AnnouncementViewModel> events = query.ToList();

                //List<Announcement> events = db.Announcements.Where(a => a.Approved == true && a.DayPosted <= DateTime.Now).OrderBy(a => a.DayPosted).ToList();

                //List<Announcement> events = rows.ToList();

                //List<Announcement> events = (from a in db.Announcements join b in db.Categories on a.CategoryID equals b.CategoryID).OrderBy(a => a.DayPosted).ToList();

                //var eventsList = (from a in db.Announcements
                //              select new { a.Category });

                //List<Announcement> events = eventsList.ToList();

                if (filter.title != null)
                {
                    ViewBag.Msg = "Filtering by: Title - " + filter.title;

                    events = db.Announcements.Where(a => a.Approved == true
                    && a.AnnouncementContent.Contains(filter.title) ||
                    a.MoreInfo.Contains(filter.title)).ToList();

                    //query = from a in db.Announcements
                    //         join b in db.Categories on a.CategoryID equals b.CategoryID
                    //         select new AnnouncementViewModel
                    //         {
                    //             EventName = a.EventName,
                    //             DayPosted = a.DayPosted,
                    //             MoreInfo = a.MoreInfo,
                    //             Category = b.Item
                    //         };
                    //events = query.ToList();
                }
                else if (filter.categoryID != -1)
                {
                    var thisCat = db.Categories.Where(a => a.CategoryID == filter.categoryID).Select(b => b.Item).FirstOrDefault();
                    ViewBag.Msg = "Filtering by: Category - " + thisCat;

                    events = db.Announcements.Where(a => a.Approved == true &&
                    a.CategoryID == filter.categoryID).OrderBy(a => a.DayPosted).ToList();
                }
                else if (filter.startDate != null)
                {
                    startDate = DateTime.Parse(filter.startDate.ToString());
                    if (filter.endDate != null && filter.endDate.ToString() != "")
                    {
                        endDate = DateTime.Parse(filter.endDate.ToString());
                    }
                    else
                        endDate = DateTime.Parse(filter.startDate.ToString());

                    ViewBag.Msg = "Filtering by: Date - " + startDate.ToShortDateString() + " to " + endDate.ToShortDateString();

                    events = db.Announcements.Where(a => a.Approved == true &&
                    a.DayPosted <= DateTime.Now &&
                    a.DayPosted.Day >= startDate.Day && a.DayPosted.Day <= endDate.Day &&
                    a.DayPosted.Month >= startDate.Month && a.DayPosted.Month <= endDate.Month &&
                    a.DayPosted.Year >= startDate.Year && a.DayPosted.Year <= endDate.Year).OrderBy(a => a.DayPosted).ToList();
                }

                ViewData["events"] = events;

                List<SelectListItem> myCategories = new List<SelectListItem>();
                myCategories.Add(new SelectListItem() { Text = "--Select a Category--", Value = "-1" });
                foreach (var cat in db.Categories)
                {
                    myCategories.Add(new SelectListItem() { Text = cat.Item, Value = cat.CategoryID.ToString() });
                }
                ViewBag.categoryID = myCategories;

                int pageSize = 7;
                int pageNumber = (1);
                return View(events.ToPagedList(pageNumber, pageSize));
            }
            return View();
        }


        // GET: Announcement/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Announcement announcement = db.Announcements.Find(id);
            if (announcement == null)
            {
                return HttpNotFound();
            }
            return View(announcement);
        }

        // POST: Announcement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Announcement announcement = db.Announcements.Find(id);
            db.Announcements.Remove(announcement);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }


    }

    public class ImageBrowserController : EditorImageBrowserController
    {
        private const string contentFolderRoot = "~/Content/";
        private const string prettyName = "Images/";
        private static readonly string[] foldersToCopy = new[] { "~/Content/shared/" };


        /// <summary>
        /// Gets the base paths from which content will be served.
        /// </summary>
        public override string ContentPath
        {
            get
            {
                return CreateUserFolder();
            }
        }

        private string CreateUserFolder()
        {
            var virtualPath = Path.Combine(contentFolderRoot, "UserFiles", prettyName);

            var path = Server.MapPath(virtualPath);
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                foreach (var sourceFolder in foldersToCopy)
                {
                    CopyFolder(Server.MapPath(sourceFolder), path);
                }
            }
            return virtualPath;
        }

        private void CopyFolder(string source, string destination)
        {
            if (!Directory.Exists(destination))
            {
                Directory.CreateDirectory(destination);
            }

            foreach (var file in Directory.EnumerateFiles(source))
            {
                var dest = Path.Combine(destination, Path.GetFileName(file));
                System.IO.File.Copy(file, dest);
            }

            foreach (var folder in Directory.EnumerateDirectories(source))
            {
                var dest = Path.Combine(destination, Path.GetFileName(folder));
                CopyFolder(folder, dest);
            }
        }
    }
}
