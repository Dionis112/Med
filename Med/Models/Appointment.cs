using System;

namespace Med.Models
{
    internal class Appointment
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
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
