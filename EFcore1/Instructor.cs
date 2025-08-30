using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore1
{
    public class Instructor
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public decimal? Salary { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }

        public decimal? HourRate { get; set; }

        public decimal? Bouns { get; set; }

        public int? Dept_ID { get; set; }
    }

}
