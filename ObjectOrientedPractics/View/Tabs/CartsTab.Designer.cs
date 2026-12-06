namespace ObjectOrientedPractics.View.Tabs
{
    partial class CartsTab
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            ItemsListBox = new ListBox();
            AddToCartButton = new Button();
            CustomerComboBox = new ComboBox();
            CustomerLabel = new Label();
            CartListBox = new ListBox();
            CartLabel = new Label();
            AmountLabel = new Label();
            AmountDigitLabel = new Label();
            CreateOrderButton = new Button();
            ClearCartButton = new Button();
            RemoveItemButton = new Button();
            ItemsLabel = new Label();
            label1 = new Label();
            DiscountsCheckedListBox = new CheckedListBox();
            label2 = new Label();
            DiscountAmountDigitLabel = new Label();
            label3 = new Label();
            TotalDigitLabel = new Label();
            SuspendLayout();
            // 
            // ItemsListBox
            // 
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.Location = new Point(3, 23);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(338, 604);
            ItemsListBox.TabIndex = 0;
            // 
            // AddToCartButton
            // 
            AddToCartButton.Location = new Point(3, 633);
            AddToCartButton.Name = "AddToCartButton";
            AddToCartButton.Size = new Size(133, 40);
            AddToCartButton.TabIndex = 1;
            AddToCartButton.Text = "Add To Cart";
            AddToCartButton.UseVisualStyleBackColor = true;
            // 
            // CustomerComboBox
            // 
            CustomerComboBox.FormattingEnabled = true;
            CustomerComboBox.Location = new Point(435, 3);
            CustomerComboBox.Name = "CustomerComboBox";
            CustomerComboBox.Size = new Size(530, 28);
            CustomerComboBox.TabIndex = 2;
            // 
            // CustomerLabel
            // 
            CustomerLabel.AutoSize = true;
            CustomerLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CustomerLabel.Location = new Point(347, 6);
            CustomerLabel.Name = "CustomerLabel";
            CustomerLabel.Size = new Size(82, 20);
            CustomerLabel.TabIndex = 3;
            CustomerLabel.Text = "Customer:";
            // 
            // CartListBox
            // 
            CartListBox.FormattingEnabled = true;
            CartListBox.Location = new Point(347, 97);
            CartListBox.Name = "CartListBox";
            CartListBox.Size = new Size(618, 204);
            CartListBox.TabIndex = 4;
            // 
            // CartLabel
            // 
            CartLabel.AutoSize = true;
            CartLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CartLabel.Location = new Point(347, 74);
            CartLabel.Name = "CartLabel";
            CartLabel.Size = new Size(42, 20);
            CartLabel.TabIndex = 5;
            CartLabel.Text = "Cart:";
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(885, 314);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(80, 23);
            AmountLabel.TabIndex = 6;
            AmountLabel.Text = "Amount:\r\n";
            // 
            // AmountDigitLabel
            // 
            AmountDigitLabel.AutoSize = true;
            AmountDigitLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountDigitLabel.Location = new Point(892, 347);
            AmountDigitLabel.Name = "AmountDigitLabel";
            AmountDigitLabel.Size = new Size(73, 38);
            AmountDigitLabel.TabIndex = 7;
            AmountDigitLabel.Text = "0,00\r\n";
            // 
            // CreateOrderButton
            // 
            CreateOrderButton.Location = new Point(347, 388);
            CreateOrderButton.Name = "CreateOrderButton";
            CreateOrderButton.Size = new Size(133, 40);
            CreateOrderButton.TabIndex = 8;
            CreateOrderButton.Text = "Create Order";
            CreateOrderButton.UseVisualStyleBackColor = true;
            // 
            // ClearCartButton
            // 
            ClearCartButton.Location = new Point(832, 388);
            ClearCartButton.Name = "ClearCartButton";
            ClearCartButton.Size = new Size(133, 40);
            ClearCartButton.TabIndex = 9;
            ClearCartButton.Text = "Clear Cart";
            ClearCartButton.UseVisualStyleBackColor = true;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Location = new Point(693, 388);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(133, 40);
            RemoveItemButton.TabIndex = 10;
            RemoveItemButton.Text = "Remove Item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            // 
            // ItemsLabel
            // 
            ItemsLabel.AutoSize = true;
            ItemsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ItemsLabel.Location = new Point(3, 0);
            ItemsLabel.Name = "ItemsLabel";
            ItemsLabel.Size = new Size(49, 20);
            ItemsLabel.TabIndex = 11;
            ItemsLabel.Text = "Items";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(347, 459);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 12;
            label1.Text = "Discounts:";
            // 
            // DiscountsCheckedListBox
            // 
            DiscountsCheckedListBox.BackColor = SystemColors.Control;
            DiscountsCheckedListBox.BorderStyle = BorderStyle.None;
            DiscountsCheckedListBox.CheckOnClick = true;
            DiscountsCheckedListBox.FormattingEnabled = true;
            DiscountsCheckedListBox.Location = new Point(347, 482);
            DiscountsCheckedListBox.Name = "DiscountsCheckedListBox";
            DiscountsCheckedListBox.Size = new Size(215, 154);
            DiscountsCheckedListBox.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(828, 459);
            label2.Name = "label2";
            label2.Size = new Size(137, 20);
            label2.TabIndex = 14;
            label2.Text = "Discount Amount:";
            // 
            // DiscountAmountDigitLabel
            // 
            DiscountAmountDigitLabel.AutoSize = true;
            DiscountAmountDigitLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DiscountAmountDigitLabel.Location = new Point(892, 491);
            DiscountAmountDigitLabel.Name = "DiscountAmountDigitLabel";
            DiscountAmountDigitLabel.Size = new Size(73, 38);
            DiscountAmountDigitLabel.TabIndex = 15;
            DiscountAmountDigitLabel.Text = "0,00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(907, 607);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 16;
            label3.Text = "TOTAL:";
            // 
            // TotalDigitLabel
            // 
            TotalDigitLabel.AutoSize = true;
            TotalDigitLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TotalDigitLabel.Location = new Point(892, 627);
            TotalDigitLabel.Name = "TotalDigitLabel";
            TotalDigitLabel.Size = new Size(73, 38);
            TotalDigitLabel.TabIndex = 17;
            TotalDigitLabel.Text = "0,00";
            // 
            // CartsTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(TotalDigitLabel);
            Controls.Add(label3);
            Controls.Add(DiscountAmountDigitLabel);
            Controls.Add(label2);
            Controls.Add(DiscountsCheckedListBox);
            Controls.Add(label1);
            Controls.Add(ItemsLabel);
            Controls.Add(RemoveItemButton);
            Controls.Add(ClearCartButton);
            Controls.Add(CreateOrderButton);
            Controls.Add(AmountDigitLabel);
            Controls.Add(AmountLabel);
            Controls.Add(CartLabel);
            Controls.Add(CartListBox);
            Controls.Add(CustomerLabel);
            Controls.Add(CustomerComboBox);
            Controls.Add(AddToCartButton);
            Controls.Add(ItemsListBox);
            Name = "CartsTab";
            Size = new Size(992, 676);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox ItemsListBox;
        private Button AddToCartButton;
        private ComboBox CustomerComboBox;
        private Label CustomerLabel;
        private ListBox CartListBox;
        private Label CartLabel;
        private Label AmountLabel;
        private Label AmountDigitLabel;
        private Button CreateOrderButton;
        private Button ClearCartButton;
        private Button RemoveItemButton;
        private Label ItemsLabel;
        private Label label1;
        private CheckedListBox DiscountsCheckedListBox;
        private Label label2;
        private Label DiscountAmountDigitLabel;
        private Label label3;
        private Label TotalDigitLabel;
    }
}
