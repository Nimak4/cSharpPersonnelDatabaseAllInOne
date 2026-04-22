using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Personnel_Database_2
{
    public partial class EmployeeSearch : Form
    {
        public EmployeeSearch()
        {
            InitializeComponent();
        }

        private void employeeBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.employeeBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.employeeDataSet);

        }

        private void EmployeeSearch_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'employeeDataSet.Employee' table. You can move, or remove it, as needed.
            this.employeeTableAdapter.Fill(this.employeeDataSet.Employee);

        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string userNameInput = textBoxUserInput.Text;
            employeeBindingSource.Filter = $"Name LIKE '%{userNameInput}%'";
            // So this SHOULD hopefully filter the data source so the data grid view only displays rows that contain a partial or full match of the name
            // Because % is the wildcard "whatever" operator, so if someone searches "ones" they should see both Victor Jones and Will Jones
        }

        private void buttonDisplayAll_Click(object sender, EventArgs e)
        {
            employeeBindingSource.RemoveFilter();
        }
    }
}
