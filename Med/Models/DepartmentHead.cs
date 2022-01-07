namespace Med.Models
{
    /// <summary>
    /// Начальники отделения
    /// </summary>
    internal class DepartmentHead
    {
        public int Id { get; set; }

        /// <summary>
        /// Заведующий врач
        /// </summary>
        public int HeadDoctorId { get; set; }

        /// <summary>
        /// Старшая медсестра
        /// </summary>
        public int HeadNurseId { get; set; }

        /// <summary>
        /// Идентификатор отделения
        /// </summary>
        public int DepartmentId { get; set; }

        public Employee HeadDoctor { get; set; }
        public Department Department { get; set; }
        public Employee HeadNurse { get; set; }
    }
}