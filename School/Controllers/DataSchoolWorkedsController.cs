using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using School.Models;

namespace School.Controllers
{
    public class DataSchoolWorkedsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: DataSchoolWorkeds
        public ActionResult Index()
        {
            var UserName = User.Identity.GetUserName();
            var x = from y in db.DataSchoolWorkeds
                    where y.UserNameId == UserName
                    select y;

            return View(x.ToList());
        }

        // GET: DataSchoolWorkeds/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DataSchoolWorked dataSchoolWorked = db.DataSchoolWorkeds.Find(id);
            if (dataSchoolWorked == null)
            {
                return HttpNotFound();
            }
            return View(dataSchoolWorked);
        }

        // GET: DataSchoolWorkeds/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DataSchoolWorkeds/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "NumberSubscribersId,NumberS,ReceivedDate,TeypDevice,NumberDevice,internet,Room")] DataSchoolWorked dataSchoolWorked)
        {
            if (ModelState.IsValid)
            {
                dataSchoolWorked.UserNameId = User.Identity.GetUserName();
                dataSchoolWorked.SchoolId = User.Identity.GetUserName();

                db.DataSchoolWorkeds.Add(dataSchoolWorked);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(dataSchoolWorked);
        }
        // GET: DataSchoolWorkeds/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DataSchoolWorked dataSchoolWorked = db.DataSchoolWorkeds.Find(id);
            if (dataSchoolWorked == null)
            {
                return HttpNotFound();
            }
            return View(dataSchoolWorked);
        }

        // POST: DataSchoolWorkeds/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Users="Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "NumberSubscribersId,NumberS,ReceivedDate,TeypDevice,NumberDevice,internet,Room")] DataSchoolWorked dataSchoolWorked)
        {
            if (ModelState.IsValid)
            {
                db.Entry(dataSchoolWorked).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(dataSchoolWorked);
        }

        // GET: DataSchoolWorkeds/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DataSchoolWorked dataSchoolWorked = db.DataSchoolWorkeds.Find(id);
            if (dataSchoolWorked == null)
            {
                return HttpNotFound();
            }
            return View(dataSchoolWorked);
        }

        // POST: DataSchoolWorkeds/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int? id)
        {

            DataSchoolWorked dataSchoolWorked = db.DataSchoolWorkeds.Find(id);
            dataSchoolWorked.UserNameId = User.Identity.GetUserName();
            db.DataSchoolWorkeds.Remove(dataSchoolWorked);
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
        public ActionResult IndexEdit()
        {
            return View(db.DataSchoolWorkeds.ToList());
        }
    }
}
