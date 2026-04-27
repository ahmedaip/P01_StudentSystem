using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    [Table("Courses")]
    public class Course
    {
        public int CourseId { get; set; }
        [MaxLength(80)]
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        ICollection<Resource> Resources { get; set; }
        ICollection<Homework> HomeworkSubmissions { get; set; }
        ICollection<StudentCourse> StudentCourses { get; set; }

    }
}
