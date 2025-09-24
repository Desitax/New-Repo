using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyProject.Data.Models
{
    public class Academy
    {
        [Key]
        public int AcademyId { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
        [Required, MaxLength(50)]
        public string City { get; set; }
        [Required]
        public int YearEstablished { get; set; }
        public ICollection<Teacher> Teachers { get; set; }
    }
}
