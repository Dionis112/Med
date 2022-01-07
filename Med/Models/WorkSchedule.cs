using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Med.Models
{
    /// <summary>
    /// График работы
    /// </summary>
    internal class WorkSchedule
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор дня недели
        /// </summary>
        public int DayId { get; set; }

        /// <summary>
        /// Идентификатор сотрудника
        /// </summary>
        public int EmployeeId { get; set; }

        /// <summary>
        /// Время начала смены
        /// </summary>
        public DateTime? DateStart { get; set; }

        /// <summary>
        /// Время конеца смены
        /// </summary>
        public DateTime? DateEnd { get; set; }

        public Employee Employee { get; set; }
        public DayWeek Day { get; set; }
    }
}
