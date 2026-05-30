using System;
using System.Windows.Forms;
using EmployeeNamespace; 

namespace EmployeeApplication
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }

        private void btnComputeSalary_Click(object sender, EventArgs e)
        {
            
            string firstName = txtFirstName.Text;
            string lastName = txtLastName.Text;
            string department = txtDepartment.Text;
            string jobTitle = txtJobTitle.Text;

           
            double ratePerHour = 0;
            int hoursWorked = 0;

            if (!double.TryParse(txtRatePerHour.Text, out ratePerHour) ||
                !int.TryParse(txtHoursWorked.Text, out hoursWorked))
            {
                MessageBox.Show("Please enter valid numeric values for Rate per hour and Total hours worked.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            PartTimeEmployee employee = new PartTimeEmployee(firstName, lastName, department, jobTitle);

           
            employee.computeSalary(hoursWorked, ratePerHour);

           
            lblDisplayFirstName.Text = " " + employee.FirstName;
            lblDisplayLastName.Text = " " + employee.LastName;
            lblDisplayBasicSalary.Text = " " + employee.getSalary().ToString("F2");
        }
    }
}