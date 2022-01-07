using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Med.Models
{
    public enum TreatmentType { Процедурное, Лекарственное }
    /// <summary>
    /// Лечение
    /// </summary>
    internal class Treatment
    {
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор записи на прием
        /// </summary>
        public int? AppointmentId { get; set; }

        /// <summary>
        /// Тип лечения
        /// </summary>
        public TreatmentType Type { get; set; }

        /// <summary>
        /// Наименование лекарства или процедуры
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Количество дней
        /// </summary>
        public int NumberDay { get; set; }

        /// <summary>
        /// Количество в день
        /// </summary>
        public string NumberInDay { get; set; }

        public Appointment Appointment { get; set; }
    }
}
