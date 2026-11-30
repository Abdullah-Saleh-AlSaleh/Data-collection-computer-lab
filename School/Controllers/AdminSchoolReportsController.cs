using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using School.Models;

namespace School.Controllers
{
    public class AdminSchoolReportsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: AdminSchoolReports
        public ActionResult Index()
        {
            return View(db.AdminSchoolReports.ToList());
        }
        public ActionResult Reports()
        {
            return View();
        }
        // GET: AdminSchoolReports/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AdminSchoolReports adminSchoolReports = db.AdminSchoolReports.Find(id);
            if (adminSchoolReports == null)
            {
                return HttpNotFound();
            }
            return View(adminSchoolReports);
        }

        // GET: AdminSchoolReports/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminSchoolReports/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,NameReport")] AdminSchoolReports adminSchoolReports)
        {
            if (ModelState.IsValid)
            {
                db.AdminSchoolReports.Add(adminSchoolReports);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(adminSchoolReports);
        }

        // GET: AdminSchoolReports/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AdminSchoolReports adminSchoolReports = db.AdminSchoolReports.Find(id);
            if (adminSchoolReports == null)
            {
                return HttpNotFound();
            }
            return View(adminSchoolReports);
        }

        // POST: AdminSchoolReports/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,NameReport")] AdminSchoolReports adminSchoolReports)
        {
            if (ModelState.IsValid)
            {
                db.Entry(adminSchoolReports).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(adminSchoolReports);
        }

        // GET: AdminSchoolReports/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AdminSchoolReports adminSchoolReports = db.AdminSchoolReports.Find(id);
            if (adminSchoolReports == null)
            {
                return HttpNotFound();
            }
            return View(adminSchoolReports);
        }

        // POST: AdminSchoolReports/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            AdminSchoolReports adminSchoolReports = db.AdminSchoolReports.Find(id);
            db.AdminSchoolReports.Remove(adminSchoolReports);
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
