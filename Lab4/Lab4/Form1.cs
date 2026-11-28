using System;
using System.Windows.Forms;
using EmployeeLibrary;

namespace Lab4
{
    public partial class Form1 : Form
    {
        private readonly Staff staff = new Staff();

        public Form1()
        {
            InitializeComponent();
            comboKind.Items.AddRange(EmployeeFactory.Kinds);
            comboKind.SelectedIndex = 0;
            ShowStaff();
        }

        private void comboKind_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] names = EmployeeFactory.ParameterNames(comboKind.SelectedIndex);
            labelFirst.Text = names[0];
            labelSecond.Text = names.Length > 1 ? names[1] : "";
            numericSecond.Visible = names.Length > 1;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int kind = comboKind.SelectedIndex;
                staff.Add(EmployeeFactory.Create(kind, textName.Text, numericFirst.Value, numericSecond.Value));
                textName.Clear();
                ShowStaff();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (listEmployees.SelectedIndex < 0)
                return;
            staff.RemoveAt(listEmployees.SelectedIndex);
            ShowStaff();
        }

        private void buttonSort_Click(object sender, EventArgs e)
        {
            staff.SortBySalary();
            ShowStaff();
        }

        private void ShowStaff()
        {
            listEmployees.Items.Clear();
            foreach (Employee employee in staff)
                listEmployees.Items.Add(employee);
            labelSummary.Text = staff.ToString();
        }
    }
}
