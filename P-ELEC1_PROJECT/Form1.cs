namespace P_ELEC1_PROJECT
{
    public partial class Form1 : Form
    {
        private readonly List<FoodItem> menu = new List<FoodItem>();
        private Order? currentOrder = null;

        public Form1()
        {
            InitializeComponent();
        }

        // Runs when the form opens: build the menu
        private void Form1_Load(object? sender, EventArgs e)
        {
            menu.Add(new FoodItem("Hamburger", 50m));
            menu.Add(new FoodItem("Cheeseburger", 65m));
            menu.Add(new FoodItem("Chicken Deluxe", 85m));
            menu.Add(new FoodItem("Smoked Bacon Burger", 95m));
            menu.Add(new FoodItem("Grilled Burger", 80m));
            menu.Add(new FoodItem("French Fries", 35m));

            cmbFood.DataSource = menu;
            cmbFood.DisplayMember = "Name";
            cmbFood.SelectedIndex = 0;
            ShowSelectedPrice();
        }

        private void cmbFood_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ShowSelectedPrice();
        }

        private void ShowSelectedPrice()
        {
            if (cmbFood.SelectedItem is FoodItem item)
                txtPrice.Text = "₱" + item.Price.ToString("N2");
        }

        // CALCULATE button
        private void btnCalculate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbFood.SelectedItem is not FoodItem item)
                    throw new ArgumentException("Please select a food item.");

                if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity))
                    throw new FormatException("Quantity must be a whole number.");

                Order order = new Order(item, quantity);   // throws if quantity <= 0
                txtTotal.Text = "₱" + order.Total.ToString("N2");

                if (!decimal.TryParse(txtCash.Text.Trim(), out decimal cash))
                    throw new FormatException("Cash payment must be a valid number.");

                order.ProcessPayment(cash);                // throws if cash is not enough

                currentOrder = order;
                txtChange.Text = "₱" + order.Change.ToString("N2");
                txtReceipt.Text = order.GetReceiptText();
            }
            catch (InsufficientPaymentException ex)
            {
                currentOrder = null;
                txtChange.Clear();
                MessageBox.Show(ex.Message, "Insufficient Payment",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (FormatException ex)
            {
                currentOrder = null;
                MessageBox.Show(ex.Message, "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                currentOrder = null;
                MessageBox.Show(ex.Message, "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                currentOrder = null;
                MessageBox.Show("Unexpected error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SAVE button
        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (currentOrder == null)
            {
                MessageBox.Show("Please click Calculate first with a valid order.",
                    "Nothing to Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                ReceiptManager.Save(currentOrder);
                MessageBox.Show("Receipt saved to:" + Environment.NewLine + ReceiptManager.DefaultPath,
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Could not save the receipt: " + ex.Message, "File Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("No permission to write the file: " + ex.Message, "File Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // LOAD RECEIPTS button (retrieve from text file)
        private void btnLoad_Click(object? sender, EventArgs e)
        {
            try
            {
                txtReceipt.Text = ReceiptManager.Load();
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(ex.Message, "No Receipts",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Could not read the receipts: " + ex.Message, "File Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CLEAR button
        private void btnClear_Click(object? sender, EventArgs e)
        {
            currentOrder = null;
            cmbFood.SelectedIndex = 0;
            txtQuantity.Clear();
            txtTotal.Clear();
            txtCash.Clear();
            txtChange.Clear();
            txtReceipt.Clear();
            txtQuantity.Focus();
        }

        // EXIT button
        private void btnExit_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?",
                "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }
    }
}
