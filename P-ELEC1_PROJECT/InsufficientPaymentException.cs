namespace P_ELEC1_PROJECT
{
    // CUSTOM EXCEPTION: thrown when the cash given is less than the total
    public class InsufficientPaymentException : Exception
    {
        public decimal Shortage { get; }

        public InsufficientPaymentException(decimal total, decimal cash)
            : base($"Insufficient payment. You are short by ₱{total - cash:N2}.")
        {
            Shortage = total - cash;
        }
    }
}
