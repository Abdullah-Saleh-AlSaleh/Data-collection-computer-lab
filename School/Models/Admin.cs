using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace School.Models
{
    public class Admin
    {
        public int id { get; set; }
        /// <summary>
        /// بيانات المدارس 
        /// </summary>
        [Display(Name = "الرقم الوزاري")]
        public string SchoolId { get; set; }
        [Display(Name = "اسم المدرسة")]
        public string SchoolName { get; set; }
        [Display(Name = "متوسط")]
        public bool SchoolTeyp { get; set; }
        [Display(Name = "ثانوي")]
        public bool SchoolTeyp1 { get; set; }
        [Display(Name = "هاتف المدرسة")]
        public string SchoolNumberPhone { get; set; }
        [Display(Name = "البريد الالكتروني")]
        public string SchoolEmail { get; set; }
        [Display(Name = "عدد الطلاب")]
        public string NumberStudent { get; set; }
        [Display(Name = "عدد الفصول")]
        public string NumberClasses { get; set; }
        [Display(Name = "اسم مدير المدرسة")]
        public string NameManageSchool { get; set; }
        [Display(Name = "جوال مدير المدرسة")]
        public string NumberPhoneManageSchool { get; set; }
        [Display(Name = "اسم المدرس")]
        public string NameTeacherSchool { get; set; }
        [Display(Name = "جوال المدرس")]
        public string NumberPhoneTeacherSchool { get; set; }
        [Display(Name = "اسم الحارس")]
        public string SchoolGuard { get; set; }
        [Display(Name = "جوال الحارس")]
        public string SchoolGuardNumberPhone { get; set; }
        public DataSchcool schcool { get; set; }
        /// <summary>
        //بيانات المعامل 
        /// </summary>
        [Display(Name = "الرقم المنافسة")]
        public string NumberSubscribersId { get; set; }
        [Display(Name = "الرقم المعمل")]
        public string NumberS { get; set; }
        [Display(Name = "تاريخ الاستلام")]
        public string ReceivedDate { get; set; }
        [Display(Name = "نوع الاجهزة")]
        public string TeypDevice { get; set; }
        [Display(Name = "عدد الاجهزة")]
        public string NumberDevice { get; set; }
        [Display(Name = "نعم")]
        public bool Yse { get; set; }
        [Display(Name = "لا")]
        public bool ON { get; set; }
        public DataSchoolWorked Worked { get; set; }
        /// <summary>
        /// التقارير
        /// </summary>
        [Display(Name = "التقارير")]
        public int AdminSchoolReportsId { get; set; }
        public AdminSchoolReports adminSchoolReports { get; set; }
    }
}