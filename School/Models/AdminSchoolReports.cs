using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace School.Models
{
    public class AdminSchoolReports
    {
        [Display(Name = "التقارير")]
        public int Id { get; set; }
        [Required]
        [Display(Name = "التقارير")]
        public string NameReport { get; set; }
        public ICollection<Admin> admins { get; set; }
    }
}