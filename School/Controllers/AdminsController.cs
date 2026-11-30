using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using School.Models;
using Microsoft.AspNet.Identity;

namespace School.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admins
        public ActionResult Index(Admin admin)
        {
            ViewBag.AdminSchoolReportsId = new SelectList(db.AdminSchoolReports, "Id", "NameReport", admin.AdminSchoolReportsId);
            // var admins = db.Admins.Include(a => a.adminSchoolReports).Include(a => a.schcool).Include(a => a.Worked);
            // return View(admins.ToList());

            
            return View();
        }
        public ActionResult t1()

        {
            var v = new DataSchoolWorked();

            

            return View(db.DataSchoolWorkeds.ToList());


        }
        public ActionResult t2()
        {


            var v = from c in db.DataSchcools
                    where c.Yse == true
                    select c;
            return View(v.ToList());
        }
        public ActionResult t3()
        {

            var v = from c in db.DataSchcools
                    where c.No == true
                    select c;
            return View(v.ToList());




        }
        public ActionResult t4()
        {

            //var Id = new DataSchoolWorked();

            //string sql = "select * from  dbo.DataSchoolWorkeds where ReceivedDate > sysdate - interval '5' year";
            //var query = from e in db.DataSchoolWorkeds
            //                get the difference in years since the birthdate
            //            let years = DateTime.Now.Year - e.ReceivedDate.Year
            //            get the date of the birthday this year
            //            let  birthdayThisYear = e.ReceivedDate.AddYears(years)
            //            select new
            //            {
            //                if the birthday hasn't passed yet this year we need years - 1
            //                Age = birthdayThisYear > DateTime.Now ? years - 5 : years
            //            };
            //var f = new DataSchoolWorked();
            //DateTime date;
            //date = Convert.ToDateTime(f.ReceivedDate);
            //double yeas = Convert.ToDouble(DateTime.Now.Subtract(date).TotalDays) / 360;
            //db.DataSchoolWorkeds.Where(a => a.ReceivedDate != null)
            //    .Select(p => p.ReceivedDate - DateTime.Now.Year)
            return View();

        }
        public ActionResult t5()
        {

            var v = from c in db.DataSchoolWorkeds
                    where c.internet == false
                    select c;
            return View(v.ToList());
        }
        public ActionResult t6()
        {
            string sql = "select * from DataSchcools where SchoolTeyp='True' and  NumberClasses > 24 or SchoolTeyp1='True' and  NumberClasses > 15";

            return View(db.DataSchcools.SqlQuery(sql));

        }
        [HttpPost]
        public ActionResult Search(string searchName)
        {
            var result = db.DataSchoolWorkeds.Where(a => a.SchoolId.Contains(searchName)
            || a.Schcool.SchoolName.Contains(searchName)
            || a.Schcool.SchoolEmail.Contains(searchName)).ToList();

            return View(result);
        }


        public ActionResult EditAdmin()
        {
          

            return View(db.DataSchoolWorkeds.ToList());

        }
        public ActionResult dd(string id, Admin admin)
        {
            ViewBag.AdminSchoolReportsId = new SelectList(db.AdminSchoolReports, "Id", "NameReport", admin.AdminSchoolReportsId);
            // var admins = db.Admins.Include(a => a.adminSchoolReports).Include(a => a.schcool).Include(a => a.Worked);
            // return View(admins.ToList());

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

        // GET: Admins/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Admin admin = db.Admins.Find(id);
            if (admin == null)
            {
                return HttpNotFound();
            }
            return View(admin);
        }

        // GET: Admins/Create
        public ActionResult Create()
        {
            ViewBag.AdminSchoolReportsId = new SelectList(db.AdminSchoolReports, "Id", "NameReport");
            ViewBag.SchoolId = new SelectList(db.DataSchcools, "SchoolId", "SchoolName");
            ViewBag.NumberSubscribersId = new SelectList(db.DataSchoolWorkeds, "NumberSubscribersId", "NumberS");
            return View();
        }

        // POST: Admins/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,SchoolId,SchoolName,SchoolTeyp,SchoolTeyp1,SchoolNumberPhone,SchoolEmail,NumberStudent,NumberClasses,NameManageSchool,NumberPhoneManageSchool,NameTeacherSchool,NumberPhoneTeacherSchool,SchoolGuard,SchoolGuardNumberPhone,NumberSubscribersId,NumberS,ReceivedDate,TeypDevice,NumberDevice,Yse,ON,AdminSchoolReportsId")] Admin admin)
        {
            if (ModelState.IsValid)
            {
                db.Admins.Add(admin);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.AdminSchoolReportsId = new SelectList(db.AdminSchoolReports, "Id", "NameReport", admin.AdminSchoolReportsId);
            ViewBag.SchoolId = new SelectList(db.DataSchcools, "SchoolId", "SchoolName", admin.SchoolId);
            ViewBag.NumberSubscribersId = new SelectList(db.DataSchoolWorkeds, "NumberSubscribersId", "NumberS", admin.NumberSubscribersId);
            return View(admin);
        }

        [Authorize(Users = "Admin")]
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

        // GET: Admins/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Admin admin = db.Admins.Find(id);
            if (admin == null)
            {
                return HttpNotFound();
            }
            return View(admin);
        }

        // POST: Admins/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Admin admin = db.Admins.Find(id);
            db.Admins.Remove(admin);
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
