using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Med.Models
{
    /// <summary>
    /// Должность
    /// </summary>
    internal class Position
    {
        public int Id { get; set; }

        /// <summary>
        /// Наименование должности
        /// </summary>
        public string PositionName { get; set; }
    }
}
