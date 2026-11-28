namespace EmployeeLibrary
{
    public class SalariedEmployee : Employee
    {
        private decimal monthlySalary;

        public SalariedEmployee(string name, decimal monthlySalary) : base(name)
        {
            MonthlySalary = monthlySalary;
        }

        public decimal MonthlySalary
        {
            get { return monthlySalary; }
            set { monthlySalary = CheckNotNegative(value); }
        }

        public override string PaymentDescription
        {
            get { return "посадовий оклад"; }
        }

        public override decimal Salary()
        {
            return monthlySalary;
        }
    }
}
