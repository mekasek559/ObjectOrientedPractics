namespace ObjectOrientedPractics.View.Tabs
{
    partial class PriorityOrdersTab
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
            StatusComboBox = new ComboBox();
            CreatedTextBox = new TextBox();
            IdTextBox = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            addressControl1 = new ObjectOrientedPractics.View.Controls.AddressControl();
            RemoveItemButton = new Button();
            ClearOrderButton = new Button();
            AddItemButton = new Button();
            AmountDigitLabel = new Label();
            AmountLabel = new Label();
            CartLabel = new Label();
            OrderItemsListBox = new ListBox();
            label5 = new Label();
            label6 = new Label();
            DeliveryTimeComboBox = new ComboBox();
            SuspendLayout();
            // 
            // StatusComboBox
            // 
            StatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(181, 112);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(215, 28);
            StatusComboBox.TabIndex = 15;
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Location = new Point(181, 75);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.ReadOnly = true;
            CreatedTextBox.Size = new Size(215, 27);
            CreatedTextBox.TabIndex = 14;
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(181, 44);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(215, 27);
            IdTextBox.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(3, 115);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 12;
            label4.Text = "Status:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(0, 78);
            label3.Name = "label3";
            label3.Size = new Size(64, 20);
            label3.TabIndex = 11;
            label3.Text = "Created:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(3, 47);
            label2.Name = "label2";
            label2.Size = new Size(27, 20);
            label2.TabIndex = 10;
            label2.Text = "ID:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 9;
            label1.Text = "Selected Order";
            // 
            // addressControl1
            // 
            addressControl1.Location = new Point(3, 169);
            addressControl1.Name = "addressControl1";
            addressControl1.Size = new Size(932, 260);
            addressControl1.TabIndex = 16;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Location = new Point(142, 697);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(133, 40);
            RemoveItemButton.TabIndex = 23;
            RemoveItemButton.Text = "Remove Item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            // 
            // ClearOrderButton
            // 
            ClearOrderButton.Location = new Point(768, 686);
            ClearOrderButton.Name = "ClearOrderButton";
            ClearOrderButton.Size = new Size(133, 40);
            ClearOrderButton.TabIndex = 22;
            ClearOrderButton.Text = "Clear Order";
            ClearOrderButton.UseVisualStyleBackColor = true;
            // 
            // AddItemButton
            // 
            AddItemButton.Location = new Point(3, 697);
            AddItemButton.Name = "AddItemButton";
            AddItemButton.Size = new Size(133, 40);
            AddItemButton.TabIndex = 21;
            AddItemButton.Text = "Add Item";
            AddItemButton.UseVisualStyleBackColor = true;
            // 
            // AmountDigitLabel
            // 
            AmountDigitLabel.AutoSize = true;
            AmountDigitLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountDigitLabel.Location = new Point(828, 645);
            AmountDigitLabel.Name = "AmountDigitLabel";
            AmountDigitLabel.Size = new Size(73, 38);
            AmountDigitLabel.TabIndex = 20;
            AmountDigitLabel.Text = "0,00\r\n";
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(821, 612);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(80, 23);
            AmountLabel.TabIndex = 19;
            AmountLabel.Text = "Amount:\r\n";
            // 
            // CartLabel
            // 
            CartLabel.AutoSize = true;
            CartLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CartLabel.Location = new Point(3, 383);
            CartLabel.Name = "CartLabel";
            CartLabel.Size = new Size(97, 20);
            CartLabel.TabIndex = 18;
            CartLabel.Text = "Order Items:";
            // 
            // OrderItemsListBox
            // 
            OrderItemsListBox.FormattingEnabled = true;
            OrderItemsListBox.Location = new Point(3, 406);
            OrderItemsListBox.Name = "OrderItemsListBox";
            OrderItemsListBox.Size = new Size(898, 204);
            OrderItemsListBox.TabIndex = 17;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label5.Location = new Point(513, 3);
            label5.Name = "label5";
            label5.Size = new Size(120, 20);
            label5.TabIndex = 24;
            label5.Text = "Priority Options";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(513, 50);
            label6.Name = "label6";
            label6.Size = new Size(103, 20);
            label6.TabIndex = 25;
            label6.Text = "Delivery Time:";
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            DeliveryTimeComboBox.FormattingEnabled = true;
            DeliveryTimeComboBox.Location = new Point(636, 47);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(215, 28);
            DeliveryTimeComboBox.TabIndex = 26;
            // 
            // PriorityOrdersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(DeliveryTimeComboBox);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(RemoveItemButton);
            Controls.Add(ClearOrderButton);
            Controls.Add(AddItemButton);
            Controls.Add(AmountDigitLabel);
            Controls.Add(AmountLabel);
            Controls.Add(CartLabel);
            Controls.Add(OrderItemsListBox);
            Controls.Add(addressControl1);
            Controls.Add(StatusComboBox);
            Controls.Add(CreatedTextBox);
            Controls.Add(IdTextBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PriorityOrdersTab";
            Size = new Size(938, 757);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox StatusComboBox;
        private TextBox CreatedTextBox;
        private TextBox IdTextBox;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Controls.AddressControl addressControl1;
        private Button RemoveItemButton;
        private Button ClearOrderButton;
        private Button AddItemButton;
        private Label AmountDigitLabel;
        private Label AmountLabel;
        private Label CartLabel;
        private ListBox OrderItemsListBox;
        private Label label5;
        private Label label6;
        private ComboBox DeliveryTimeComboBox;
    }
}
