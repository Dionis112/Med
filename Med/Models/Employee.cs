using System;
using System.Collections.Generic;

namespace Med.Models
{
    /// <summary>
    /// Сотрудники
    /// </summary>
    internal class Employee : Person
    {
        /// <summary>
        /// Дата приема на работу
        /// </summary>
        public DateTime DateEmployment { get; set; }

        /// <summary>
        /// Образование
        /// </summary>
        public string? Education { get; set; }

        /// <summary>
        /// Идентификатор должности
        /// </summary>
        public int PositionId { get; set; }

        /// <summary>
        /// Идентификатор отделения
        /// </summary>
        public int DepartmentId { get; set; }


        public Position Position { get; set; } = new();
        public Department Department { get; set; } = new();
        public List<WorkSchedule> WorkSchedules { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
    }
}
