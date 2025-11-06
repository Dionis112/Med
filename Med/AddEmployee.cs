using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Med
{
    public partial class AddEmployee : Form
    {

        Models.ApplicationContext context;
        public AddEmployee()
        {
            InitializeComponent();
            context = new Models.ApplicationContext();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Models.Employee employee = new()
            {
                FirstName = firstNameBox.Text,
                LastName = lastNameBox.Text,
                MiddleName = middleNameBox.Text,
                Birthday = DateTime.Parse(birthDateBox.Text),
                DateEmployment = DateTime.Parse(dateEmploymentBox.Text),
                Education = educationBox.Text,
                Address = addressBox.Text,
                Phone = "+7" + phoneBox.Text,
                
            };

            var position = context.Positions.FirstOrDefault(p => p.Name == positionBox.Text);
            if(position != null)
            {
                employee.PositionId = position.Id;
            }

            var department = context.Departments.FirstOrDefault(d => d.Name == departmentBox.Text);
            if(department != null)
            {
                employee.DepartmentId = department.Id;
            }

            context.Employees.Add(employee);
            context.SaveChanges();

            Close();
        }

        private void AddEmployee_Load(object sender, EventArgs e)
        {
            int count = 0;

            var positions = context.Positions.ToList();
            foreach (var item in positions)
            {
                positionBox.Items.Insert(count, item.Name);
                count++;
            }

            count = 0;

            var departmens = context.Departments.ToList();
            foreach (var item in departmens)
            {
                departmentBox.Items.Insert(count, item.Name);
                count++;
            }

            dateEmploymentBox.Text = DateTime.Now.AddYears(-50).ToString();
            birthDateBox.Text = DateTime.Now.AddYears(-50).ToString();
        }

        private void AddEmployee_FormClosing(object sender, FormClosingEventArgs e)
        {
            context.Dispose();
        }
    }
}
