namespace EmployeeLibrary
{
    public class PieceworkEmployee : Employee
    {
        private decimal pieces;
        private decimal pricePerPiece;

        public PieceworkEmployee(string name, decimal pieces, decimal pricePerPiece) : base(name)
        {
            Pieces = pieces;
            PricePerPiece = pricePerPiece;
        }

        public decimal Pieces
        {
            get { return pieces; }
            set { pieces = CheckNotNegative(value); }
        }

        public decimal PricePerPiece
        {
            get { return pricePerPiece; }
            set { pricePerPiece = CheckNotNegative(value); }
        }

        public override string PaymentDescription
        {
            get { return $"відрядна оплата: {pieces:0.##} шт. × {pricePerPiece:N2} грн"; }
        }

        public override decimal Salary()
        {
            return pieces * pricePerPiece;
        }
    }
}
