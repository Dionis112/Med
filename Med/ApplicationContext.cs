using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Med.Models
{
    internal class ApplicationContext : DbContext
    {
        public DbSet<AnalysisResults> AnalysisResults { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<DayWeek> DayWeeks { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<DepartmentHead> DepartmentHeads { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Treatment> Treatments { get; set; }
        public DbSet<WorkSchedule> WorkSchedules { get; set; }
        


        public ApplicationContext()
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql("server=80.87.111.39;user=denis778322877;password=0swUPC2BfYLv;database=MedDB;",
                new MySqlServerVersion(new Version(10, 3, 32)));
        }
    }
}
