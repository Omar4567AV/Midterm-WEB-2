using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace UMS.DAL.Models
{
public class CourseEntity: BaseEntity
    {
        [Required]
        public string CourseName { get; set; }
        [Required]
        public string CourseCode { get; set; }
        [Required]
        public int CreditHours { get; set; }    

    }
}
