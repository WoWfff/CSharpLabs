namespace EmployeeLibrary
{
    public class HourlyEmployee : Employee
    {
        private decimal hours;
        private decimal rate;

        public HourlyEmployee(string name, decimal hours, decimal rate) : base(name)
        {
            Hours = hours;
            Rate = rate;
        }

        public decimal Hours
        {
            get { return hours; }
            set { hours = CheckNotNegative(value); }
        }

        public decimal Rate
        {
            get { return rate; }
            set { rate = CheckNotNegative(value); }
        }

        public override string PaymentDescription
        {
            get { return $"погодинна оплата: {hours:0.##} год × {rate:N2} грн"; }
        }

        public override decimal Salary()
        {
            return hours * rate;
        }
    }
}
