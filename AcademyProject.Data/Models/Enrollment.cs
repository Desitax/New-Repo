using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyProject.Data.Models
{
    [PrimaryKey(nameof(StudentId),nameof(CourseId))]
    public class Enrollment
    {
        [ForeignKey("Student")]
        public int StudentId {  get; set; }
        public Student Student { get; set; }

        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public Course Course { get; set; }

        [Required]
        public DateTime DateEnrolled {  get; set; }
        [Range(2, 6)]
        public double Grade {  get; set; }
    }
}
