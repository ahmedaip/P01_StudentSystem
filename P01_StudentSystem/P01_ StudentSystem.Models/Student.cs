using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    [Table("Students")]
    public class Student
    {
        public int StudentId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(10)]
        [MinLength(10)]
        [Unicode(false)]
        public string? PhoneNumber { get; set; }
        public DateTime RegisteredOn { get; set; }
        public DateTime? Birthday { get; set; }
        ICollection<Homework> HomeworkSubmissions { get; set; }
        ICollection<StudentCourse> StudentCourses { get; set; }


    }
}
