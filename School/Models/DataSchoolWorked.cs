using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace School.Models
{
    public class DataSchoolWorked
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [Display(Name = "الرقم المنافسة")]
        public string NumberSubscribersId { get; set; }

        [Required]
        [Display(Name = "الرقم المعمل")]
        public string NumberS { get; set; }
        [Required]
        [Display(Name = "تاريخ الاستلام")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime ReceivedDate { get; set; }

        [Required]
        [Display(Name = "نوع الاجهزة")]
        public string TeypDevice { get; set; }
        [Required]
        [Display(Name = "عدد الاجهزة")]
        public string NumberDevice { get; set; }
        [Display(Name = "توفر الانترنت")]
        public bool internet { get; set; }

        [Display(Name = "توفر مكان لمعمل اضافي")]
        public bool Room { get; set; }
        
        [Display(Name = "الرقم الوزاري")]
        public string SchoolId { get; set; }
        public virtual DataSchcool Schcool { get; set; }
        public string UserNameId { get;  set; }
        public virtual ApplicationUser User { get; set; }

    }
}