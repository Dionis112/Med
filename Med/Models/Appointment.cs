using System;
using System.ComponentModel.DataAnnotations;

namespace Med.Models
{
    /// <summary>
    /// Приём врача
    /// </summary>
    internal class Appointment
    {
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор врача
        /// </summary>
        public int EmployeeId { get; set; }

        /// <summary>
        /// Идентификатор пациента
        /// </summary>
        public int PatientId { get; set; }

        /// <summary>
        /// Жалобы
        /// </summary>
        public string Complaints { get; set; }

        /// <summary>
        /// Дата приема
        /// </summary>
        public DateTime? DateAppointment { get; set; }

        public Employee Employee { get; set; }
        public Patient Patient { get; set; }
    }
}
