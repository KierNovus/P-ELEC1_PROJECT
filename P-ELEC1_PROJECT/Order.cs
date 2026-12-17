namespace P_ELEC1_PROJECT
{
    public class Order
    {
        private int _quantity;
        private decimal _cash;
        private const int BulkQuantity = 10;      // 10 or more items
        private const decimal BulkDiscount = 10;  // gets 10% off

        public FoodItem Item { get; }
        public DateTime OrderDate { get; }
        public decimal Change { get; private set; }
        public decimal Cash { get { return _cash; } }

        // ENCAPSULATION: quantity is validated in the setter
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Quantity must be at least 1.");
                _quantity = value;
            }
        }

        // CONSTRUCTOR OVERLOADING
        public Order(FoodItem item) : this(item, 1) { }

        public Order(FoodItem item, int quantity)
        {
            Item = item;
            Quantity = quantity;
            OrderDate = DateTime.Now;
        }

        // POLYMORPHISM (METHOD OVERLOADING): same name, different parameters
        public decimal CalculateTotal()
        {
            return Item.Price * Quantity;
        }

        public decimal CalculateTotal(decimal discountPercent)
        {
            if (discountPercent < 0 || discountPercent > 100)
                throw new ArgumentException("Discount must be between 0 and 100.");
            decimal subtotal = Item.Price * Quantity;
            return subtotal - (subtotal * discountPercent / 100m);
        }

        public decimal DiscountPercent
        {
            get { return Quantity >= BulkQuantity ? BulkDiscount : 0; }
        }

        public decimal Total
        {
            get
            {
                return DiscountPercent > 0 ? CalculateTotal(DiscountPercent) : CalculateTotal();
            }
        }

        public void ProcessPayment(decimal cash)
        {
            if (cash <= 0)
                throw new ArgumentException("Cash payment must be greater than zero.");
            if (cash < Total)
                throw new InsufficientPaymentException(Total, cash);

            _cash = cash;
            Change = cash - Total;
        }

        public string GetReceiptText()
        {
            var lines = new List<string>
            {
                "Date         : " + OrderDate.ToString("yyyy-MM-dd hh:mm tt"),
                "Food Item    : " + Item.Name,
                "Unit Price   : ₱" + Item.Price.ToString("N2"),
                "Quantity     : " + Quantity
            };
            if (DiscountPercent > 0)
                lines.Add("Discount     : " + DiscountPercent.ToString("0.##") + "%");
            lines.Add("Total Amount : ₱" + Total.ToString("N2"));
            lines.Add("Cash Payment : ₱" + Cash.ToString("N2"));
            lines.Add("Change       : ₱" + Change.ToString("N2"));
            return string.Join(Environment.NewLine, lines);
        }
    }
}
