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
            //Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql("server=80.87.111.39;user=denis778322877;password=0swUPC2BfYLv;database=MedDB;",
                new MySqlServerVersion(new Version(10, 3, 32)));
        }

        public void Seed()
        {
            using (var ac = new ApplicationContext())
            {
                AddDays(ac);
                AddPositions(ac);
                AddDepartment(ac);
            }
        }

        private static void AddDays(ApplicationContext ac)
        {
            var daysWeek = ac.DayWeeks.ToList();
            if (daysWeek.Count > 0)
            {
                return;
            }

            daysWeek = new List<DayWeek>
                {
                    new DayWeek
                    {
                        Day = "Monday",
                    },
                    new DayWeek
                    {
                        Day = "Tuesday",
                    },
                    new DayWeek {
                        Day = "Wednesday",
                    },
                    new DayWeek
                    {
                        Day = "Thursday",
                    },
                    new DayWeek
                    {
                        Day = "Friday",
                    },
                    new DayWeek
                    {
                        Day = "Saturday",
                    },
                    new DayWeek
                    {
                        Day = "Sunday",
                    }
                };

            ac.DayWeeks.AddRange(daysWeek);
            ac.SaveChanges();
        }

        private static void AddPositions(ApplicationContext ac)
        {
            var positions = ac.Positions.ToList();
            if (positions.Count > 0)
            {
                return;
            }

            positions = new List<Position>
            {
                new Position
                {
                    Name = "Главный врач",
                },
                new Position
                {
                    Name = "Врач",
                },
                new Position
                {
                    Name = "Медсестра",
                },
                new Position
                {
                    Name = "Медбрат",
                },
                new Position
                {
                    Name = "Терапевт",
                },
                new Position
                {
                    Name = "Педиатр",
                }
            };

            ac.Positions.AddRange(positions);
            ac.SaveChanges();
        }

        private static void AddDepartment(ApplicationContext ac)
        {
            var department = ac.Departments.ToList();
            if (department.Count > 0)
            {
                return;
            }

            department = new List<Department>
            {
                new Department
                {
                    Name = "Терапевтическое отделение",

                },
                new Department
                {
                    Name = "Хирургическое отделение",
                },
                new Department
                {
                    Name = "Административное отделение",
                },
                new Department
                {
                    Name = "Гастроэнтерологическое отделение",
                }
            };

            ac.Departments.AddRange(department);
            ac.SaveChanges();
        }
    }
}
