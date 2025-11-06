using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Med.Extension
{
    public static class ControlExtension
    {
        public static TabPage GetActionPage(this TabControl tabControl)
        {
            return tabControl.TabPages[tabControl.SelectedIndex];
        }

        public static DataGridView GetDataGrid(this TabControl tabControl)
        {
            var tabPage = tabControl.TabPages[tabControl.SelectedIndex];
            var index = tabControl.Controls.IndexOf(tabPage);
            return (DataGridView)tabPage.Controls[0];
        }
    }
}
