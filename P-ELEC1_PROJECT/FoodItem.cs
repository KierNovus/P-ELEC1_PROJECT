namespace P_ELEC1_PROJECT
{
    // CLASS + ENCAPSULATION: private fields, public properties with validation
    public class FoodItem
    {
        private string _name = "";
        private decimal _price;

        // CONSTRUCTOR
        public FoodItem(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Food name cannot be empty.");
                _name = value;
            }
        }

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }
    }
}
