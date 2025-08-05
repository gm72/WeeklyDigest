using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using NSCToday.Models;

namespace NSCToday.Controllers
{
    public class ExternalEmailController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: ExternalEmail
        public ActionResult Index()
        {
            return View(db.ExternalEmails.ToList());
        }

        // GET: ExternalEmail/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExternalEmail externalEmail = db.ExternalEmails.Find(id);
            if (externalEmail == null)
            {
                return HttpNotFound();
            }
            return View(externalEmail);
        }

        // GET: ExternalEmail/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ExternalEmail/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ExternalEmailID,EmailAddress,FirstName,LastName")] ExternalEmail externalEmail)
        {
            if (ModelState.IsValid)
            {
                db.ExternalEmails.Add(externalEmail);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(externalEmail);
        }

        // GET: ExternalEmail/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExternalEmail externalEmail = db.ExternalEmails.Find(id);
            if (externalEmail == null)
            {
                return HttpNotFound();
            }
            return View(externalEmail);
        }

        // POST: ExternalEmail/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ExternalEmailID,EmailAddress,FirstName,LastName")] ExternalEmail externalEmail)
        {
            if (ModelState.IsValid)
            {
                db.Entry(externalEmail).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(externalEmail);
        }

        // GET: ExternalEmail/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExternalEmail externalEmail = db.ExternalEmails.Find(id);
            if (externalEmail == null)
            {
                return HttpNotFound();
            }
            return View(externalEmail);
        }

        // POST: ExternalEmail/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ExternalEmail externalEmail = db.ExternalEmails.Find(id);
            db.ExternalEmails.Remove(externalEmail);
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
}
