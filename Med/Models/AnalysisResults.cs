using System;

namespace Med.Models
{
    internal class AnalysisResults
    {
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор записи на прием
        /// </summary>
        public int AppointmentId { get; set; }

        /// <summary>
        /// Дата проведения анализов
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Результат
        /// </summary>
        public string Result { get; set; }

        public Appointment Appointment { get; set; }

    }
}
