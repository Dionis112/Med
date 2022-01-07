using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Med.Models
{
    internal class DayWeek
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Day { get; set; }
    }
}
