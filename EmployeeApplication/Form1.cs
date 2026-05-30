using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" ||
    textBox2.Text == "" ||
    textBox3.Text == "" ||
    textBox4.Text == "" ||
    textBox5.Text == "" ||
    textBox6.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            double ratePerHour;
            double hoursWorked;

            if (!double.TryParse(textBox5.Text, out ratePerHour))
            {
                MessageBox.Show("Rate Per Hour must be a number.");
                return;
            }

            if (!double.TryParse(textBox6.Text, out hoursWorked))
            {
                MessageBox.Show("Hours Worked must be a number.");
                return;
            }

            if (ratePerHour < 0 || hoursWorked < 0)
            {
                MessageBox.Show("Values cannot be negative.");
                return;
            }

            PartTimeEmployee employee = new PartTimeEmployee();

            employee.FirstName = textBox1.Text;
            employee.LastName = textBox2.Text;
            employee.Department = textBox3.Text;
            employee.JobTitle = textBox4.Text;

            employee.RatePerHour = ratePerHour;
            employee.HoursWorked = hoursWorked;

            double salary = employee.BasicSalary();

            label7.Text =
                "\n     ----------------------------------      " +
                "\nFirst Name: " + employee.FirstName +
                "\nLast Name: " + employee.LastName +
                "\nDepartment: " + employee.Department +
                "\nJob Title: " + employee.JobTitle +
                "\nHours Worked: " + employee.HoursWorked +
                "\nRate Per Hour: ₱" + employee.RatePerHour +
                "\nBasic Salary: ₱" + salary.ToString("N2");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();

            label7.Text = "";

            textBox1.Focus();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
    }
}
