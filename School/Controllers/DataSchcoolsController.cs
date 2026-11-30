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
    [Authorize]
    public class DataSchcoolsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();



        // GET: DataSchcools
        public ActionResult Index()
        {
            return View();
            //var sql = db.ataSchcools.ToList();
            //return View(sql);
        }

        // GET: DataSchcools/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DataSchcool dataSchcool = db.DataSchcools.Find(id);
            if (dataSchcool == null)
            {
                return HttpNotFound();
            }

            return View(dataSchcool);
        }

        // GET: DataSchcools/Create
        public ActionResult Create( )
        {
            ViewBag.Email= User.Identity.GetEmailAdress();


            return View();
        }

        // POST: DataSchcools/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "SchoolId,SchoolName,SchoolTeyp,SchoolTeyp1,SchoolNumberPhone,SchoolEmail,NumberStudent,NumberClasses,NameManageSchool,NumberPhoneManageSchool,NameTeacherSchool,NumberPhoneTeacherSchool,SchoolGuard,SchoolGuardNumberPhone,Yse,No")] DataSchcool dataSchcool )
        {
            if (ModelState.IsValid)
            {

               dataSchcool.SchoolId = User.Identity.GetUserName();
                dataSchcool.SchoolEmail = User.Identity.GetEmailAdress();
                
                db.DataSchcools.Add(dataSchcool);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(dataSchcool);
        }

        // GET: DataSchcools/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DataSchcool dataSchcool = db.DataSchcools.Find(id);
            if (dataSchcool == null)
            {
                return HttpNotFound();
            }
            return View(dataSchcool);
        }

        // POST: DataSchcools/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "SchoolId,SchoolName,SchoolTeyp,SchoolTeyp1,SchoolNumberPhone,SchoolEmail,NumberStudent,NumberClasses,NameManageSchool,NumberPhoneManageSchool,NameTeacherSchool,NumberPhoneTeacherSchool,SchoolGuard,SchoolGuardNumberPhone,YseNo")] DataSchcool dataSchcool)
        {
            if (ModelState.IsValid)
            {
                var UserId = User.Identity.GetUserName();
                dataSchcool.SchoolEmail = User.Identity.GetEmailAdress();
                db.Entry(dataSchcool).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(dataSchcool);
        }

        // GET: DataSchcools/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DataSchcool dataSchcool = db.DataSchcools.Find(id);
            if (dataSchcool == null)
            {
                return HttpNotFound();
            }
            return View(dataSchcool);
        }

        // POST: DataSchcools/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            DataSchcool dataSchcool = db.DataSchcools.Find(id);
            db.DataSchcools.Remove(dataSchcool);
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
        public ActionResult GetDataSchool()
        {

            var UserId = User.Identity.GetUserName();
            //var schcool = new DataSchcool();
            //var App = new ApplicationUser();
            // App.UserName = schcool.SchoolId;
       
            var x = from A in db.DataSchcools
                    where A.SchoolId  == UserId
                    select A;
            return View(x.ToList());
        }
}
}

