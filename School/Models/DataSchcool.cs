using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace School.Models
{
    public class DataSchcool
    {
        [Key]
        [Display(Name = "الرقم الوزاري")]
        public string SchoolId { get; set; }
        [Required]
        [Display(Name = "اسم المدرسة")]
        public string SchoolName { get; set; }
        [Required]
        [Display(Name = "متوسط")]
        public bool SchoolTeyp { get; set; }
        [Required]
        [Display(Name = "ثانوي")]
        public bool SchoolTeyp1 { get; set; }
        [Required]
        [Display(Name = "هاتف المدرسة")]
        public string SchoolNumberPhone { get; set; }
        [EmailAddress]
        [Display(Name = "البريد الالكتروني")]
        public string SchoolEmail { get; set; }
        [Required]
        [Display(Name = "عدد الطلاب")]
        public string NumberStudent { get; set; }
        [Required]
        [Display(Name = "عدد الفصول")]
        public int NumberClasses { get; set; }
        [Required]
        [Display(Name = "اسم مدير المدرسة")]
        public string NameManageSchool { get; set; }
        [Required]
        [Display(Name = "جوال مدير المدرسة")]
        public string NumberPhoneManageSchool { get; set; }
        [Required]
        [Display(Name = "اسم المدرس")]
        public string NameTeacherSchool { get; set; }
        [Required]
        [Display(Name = "جوال المدرس")]
        public string NumberPhoneTeacherSchool { get; set; }
        [Required]
        [Display(Name = "اسم الحارس")]
        public string SchoolGuard { get; set; }
        [Required]
        [Display(Name = "جوال الحارس")]
        public string SchoolGuardNumberPhone { get; set; }
        [Required]
        [Display(Name = "هل يوجد معمل ")]
        public bool Yse { get; set; }
        public bool No { get; set; }

        //public virtual DataSchoolWorked DataSchoolWorked { get; set; }

        public string UserNameId { get; private    set; }
        public virtual ApplicationUser User { get; set; }
    }
}