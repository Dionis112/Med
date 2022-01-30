using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Med
{
    public partial class Form1 : Form
    {
        private Models.ApplicationContext context;

        public Form1()
        {
            InitializeComponent();
            context = new Models.ApplicationContext();
            context.Seed();
            tabControl1_SelectedIndexChanged(this.tabControl1, null);
        }

        private void tabControl1_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            var tabControl = (TabControl)sender;
            switch (tabControl1.SelectedIndex)
            {
                case 0:
                    {
                        var tabPage = tabControl.TabPages[tabControl1.SelectedIndex];
                        var index = tabControl.Controls.IndexOf(tabPage);
                        var dataGrid = (DataGridView)tabPage.Controls[index];

                        dataGrid.DataSource = context.Patients.Select(s => new
                        {
                            Номер = s.Id,
                            Фамилия = s.LastName,
                            Имя = s.FirstName,
                            Отчество = s.MiddleName,
                            Номер_телефона = s.Phone,
                            Дата_рождения = s.Birthday.Date,
                            Адрес_проживание = s.Address,
                            Пол = s.Gender ? "Мужской" : "Женский",
                        }).ToList();
                    }
                    break;
                case 1:
                    {
                        var tabPage = tabControl.TabPages[tabControl1.SelectedIndex];
                        var index = tabControl.Controls.IndexOf(tabPage);
                        var dataGrid = (DataGridView)tabPage.Controls[0];

                        dataGrid.DataSource = context.Employees.Select(s => new
                        {
                            Номер = s.Id,
                            Фамилия = s.LastName,
                            Имя = s.FirstName,
                            Отчество = s.MiddleName,
                            Дата_рождения = s.Birthday,
                            Номер_телефона = s.Phone,
                            Адрес_проживание = s.Address,
                            Образование = s.Education,
                            Должность = context.Positions.FirstOrDefault(p => p.Id == s.PositionId).PositionName
                        }).ToList();
                    }
                    break;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            context.Dispose();
        }

        private void button1_Click(object sender, System.EventArgs e)
        {

        }
    }
}
