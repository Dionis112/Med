using System;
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
        public string LastName { get; set; }
        /// <summary>
        /// Имя
        /// </summary>
        public string FirstName { get; set; }
        /// <summary>
        /// Отчество
        /// </summary>
        public string MiddleName { get; set; }
        /// <summary>
        /// Дата рождения
        /// </summary>
        public DateTime? Birthday { get; set; }
        /// <summary>
        /// Адрес
        /// </summary>
        public string? Address { get; set; }
        /// <summary>
        /// Контактный телефон
        /// </summary>
        public string? Phone { get; set; }
    }
}
