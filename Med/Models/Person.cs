using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Med.Models
{
    internal class Person
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Фамилия
        /// </summary>
        [DisplayName("Фамилия")]
        public string LastName { get; set; }

        /// <summary>
        /// Имя
        /// </summary>
        [DisplayName("Имя")]
        public string FirstName { get; set; }

        /// <summary>
        /// Отчество
        /// </summary>
        [DisplayName("Отчество")]
        public string MiddleName { get; set; }

        /// <summary>
        /// Дата рождения
        /// </summary>
        [DisplayName("Дата рождения")]
        public DateTime Birthday { get; set; }

        /// <summary>
        /// Адрес проживания
        /// </summary>
        [DisplayName("Адрес проживания")]
        public string? Address { get; set; }

        /// <summary>
        /// Контактный телефон
        /// </summary>
        [DisplayName("Контактный телефон")]
        public string? Phone { get; set; }
    }
}
