using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Med.Models
{
    /// <summary>
    /// Отделение
    /// </summary>
    internal class Department
    {
        public int Id { get; set; }

        /// <summary>
        /// Название отделения
        /// </summary>
        public string? DepartmentName { get; set; }
        /// <summary>
        /// Этаж
        /// </summary>
        public byte Level { get; set; }
        /// <summary>
        /// Корпус
        /// </summary>
        public string? Building { get; set; }
        /// <summary>
        /// Количество врачей
        /// </summary>
        public int NumberDoctors { get; set; }
        /// <summary>
        /// Количество медсестер
        /// </summary>
        public int NumberNurses { get; set; }
        /// <summary>
        /// Количество больничных мест
        /// </summary>
        public int NumberSeats { get; set; }

        public List<Employee> Employees { get; set; }
    }
}
