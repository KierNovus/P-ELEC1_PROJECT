namespace P_ELEC1_PROJECT
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblFood = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            lblTotal = new Label();
            lblCash = new Label();
            lblChange = new Label();
            cmbFood = new ComboBox();
            txtPrice = new TextBox();
            txtQuantity = new TextBox();
            txtTotal = new TextBox();
            txtCash = new TextBox();
            txtChange = new TextBox();
            btnCalculate = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            btnClear = new Button();
            btnExit = new Button();
            txtReceipt = new TextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(240, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Simple Food Ordering";
            // 
            // lblFood
            // 
            lblFood.AutoSize = true;
            lblFood.Location = new Point(30, 73);
            lblFood.Name = "lblFood";
            lblFood.Size = new Size(64, 15);
            lblFood.TabIndex = 1;
            lblFood.Text = "Food Item:";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(30, 113);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(61, 15);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Unit Price:";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(30, 153);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(56, 15);
            lblQuantity.TabIndex = 3;
            lblQuantity.Text = "Quantity:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(30, 193);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(83, 15);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Total Amount:";
            // 
            // lblCash
            // 
            lblCash.AutoSize = true;
            lblCash.Location = new Point(30, 233);
            lblCash.Name = "lblCash";
            lblCash.Size = new Size(86, 15);
            lblCash.TabIndex = 5;
            lblCash.Text = "Cash Payment:";
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(30, 273);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(51, 15);
            lblChange.TabIndex = 6;
            lblChange.Text = "Change:";
            // 
            // cmbFood
            // 
            cmbFood.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFood.Location = new Point(170, 70);
            cmbFood.Name = "cmbFood";
            cmbFood.Size = new Size(240, 23);
            cmbFood.TabIndex = 0;
            cmbFood.SelectedIndexChanged += cmbFood_SelectedIndexChanged;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(170, 110);
            txtPrice.Name = "txtPrice";
            txtPrice.ReadOnly = true;
            txtPrice.Size = new Size(240, 23);
            txtPrice.TabIndex = 7;
            txtPrice.TabStop = false;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(170, 150);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(240, 23);
            txtQuantity.TabIndex = 1;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(170, 190);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(240, 23);
            txtTotal.TabIndex = 8;
            txtTotal.TabStop = false;
            // 
            // txtCash
            // 
            txtCash.Location = new Point(170, 230);
            txtCash.Name = "txtCash";
            txtCash.Size = new Size(240, 23);
            txtCash.TabIndex = 2;
            // 
            // txtChange
            // 
            txtChange.Location = new Point(170, 270);
            txtChange.Name = "txtChange";
            txtChange.ReadOnly = true;
            txtChange.Size = new Size(240, 23);
            txtChange.TabIndex = 9;
            txtChange.TabStop = false;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(30, 320);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(95, 35);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(135, 320);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(95, 35);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(240, 320);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(95, 35);
            btnLoad.TabIndex = 5;
            btnLoad.Text = "Load Receipts";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(345, 320);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(95, 35);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(450, 320);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(95, 35);
            btnExit.TabIndex = 7;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // txtReceipt
            // 
            txtReceipt.Font = new Font("Consolas", 10F);
            txtReceipt.Location = new Point(30, 375);
            txtReceipt.Multiline = true;
            txtReceipt.Name = "txtReceipt";
            txtReceipt.ReadOnly = true;
            txtReceipt.ScrollBars = ScrollBars.Vertical;
            txtReceipt.Size = new Size(515, 200);
            txtReceipt.TabIndex = 10;
            txtReceipt.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(645, 600);
            Controls.Add(lblTitle);
            Controls.Add(lblFood);
            Controls.Add(lblPrice);
            Controls.Add(lblQuantity);
            Controls.Add(lblTotal);
            Controls.Add(lblCash);
            Controls.Add(lblChange);
            Controls.Add(cmbFood);
            Controls.Add(txtPrice);
            Controls.Add(txtQuantity);
            Controls.Add(txtTotal);
            Controls.Add(txtCash);
            Controls.Add(txtChange);
            Controls.Add(btnCalculate);
            Controls.Add(btnSave);
            Controls.Add(btnLoad);
            Controls.Add(btnClear);
            Controls.Add(btnExit);
            Controls.Add(txtReceipt);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Food Ordering System";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblFood;
        private Label lblPrice;
        private Label lblQuantity;
        private Label lblTotal;
        private Label lblCash;
        private Label lblChange;
        private ComboBox cmbFood;
        private TextBox txtPrice;
        private TextBox txtQuantity;
        private TextBox txtTotal;
        private TextBox txtCash;
        private TextBox txtChange;
        private Button btnCalculate;
        private Button btnSave;
        private Button btnLoad;
        private Button btnClear;
        private Button btnExit;
        private TextBox txtReceipt;
    }
}
