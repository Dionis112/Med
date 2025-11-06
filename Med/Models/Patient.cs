using System.Collections.Generic;
using System.ComponentModel;

namespace Med.Models
{
    /// <summary>
    /// Пациенты
    /// </summary>
    internal class Patient : Person
    {
        /// <summary>
        /// Пол пациента
        /// </summary>
        public bool Gender { get; set; }

        public List<Appointment> Appointments { get; set; } = new List<Appointment>();

    }
}
