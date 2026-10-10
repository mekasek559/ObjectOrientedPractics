namespace ObjectOrientedPractics.View.Tabs
{
    partial class CustomersTab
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
            AddressTextBox = new TextBox();
            AddressLabel = new Label();
            FullNameTextBox = new TextBox();
            FullNameLabel = new Label();
            IdLabel = new Label();
            IdTextBox = new TextBox();
            SelectedICustomerLabel = new Label();
            CustomerslistBox = new ListBox();
            CustomerssLabel = new Label();
            AddButton = new Button();
            RemoveButton = new Button();
            ButtonTableLayoutPanel = new TableLayoutPanel();
            LeftPanel = new Panel();
            RightPanel = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            ButtonTableLayoutPanel.SuspendLayout();
            LeftPanel.SuspendLayout();
            RightPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // AddressTextBox
            // 
            AddressTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            AddressTextBox.BackColor = SystemColors.Control;
            AddressTextBox.BorderStyle = BorderStyle.FixedSingle;
            AddressTextBox.Location = new Point(3, 256);
            AddressTextBox.MaximumSize = new Size(700, 160);
            AddressTextBox.Multiline = true;
            AddressTextBox.Name = "AddressTextBox";
            AddressTextBox.Size = new Size(468, 160);
            AddressTextBox.TabIndex = 8;
            // 
            // AddressLabel
            // 
            AddressLabel.AutoSize = true;
            AddressLabel.Location = new Point(8, 233);
            AddressLabel.Name = "AddressLabel";
            AddressLabel.Size = new Size(65, 20);
            AddressLabel.TabIndex = 7;
            AddressLabel.Text = "Address:";
            // 
            // FullNameTextBox
            // 
            FullNameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            FullNameTextBox.BackColor = SystemColors.Control;
            FullNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            FullNameTextBox.Location = new Point(3, 121);
            FullNameTextBox.MaximumSize = new Size(700, 92);
            FullNameTextBox.Multiline = true;
            FullNameTextBox.Name = "FullNameTextBox";
            FullNameTextBox.Size = new Size(468, 92);
            FullNameTextBox.TabIndex = 6;
            // 
            // FullNameLabel
            // 
            FullNameLabel.AutoSize = true;
            FullNameLabel.Location = new Point(8, 98);
            FullNameLabel.Name = "FullNameLabel";
            FullNameLabel.Size = new Size(79, 20);
            FullNameLabel.TabIndex = 5;
            FullNameLabel.Text = "Full Name:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(8, 52);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(25, 20);
            IdLabel.TabIndex = 3;
            IdLabel.Text = "Id:";
            // 
            // IdTextBox
            // 
            IdTextBox.BackColor = SystemColors.Control;
            IdTextBox.BorderStyle = BorderStyle.FixedSingle;
            IdTextBox.Location = new Point(92, 49);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(159, 27);
            IdTextBox.TabIndex = 1;
            // 
            // SelectedICustomerLabel
            // 
            SelectedICustomerLabel.AutoSize = true;
            SelectedICustomerLabel.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            SelectedICustomerLabel.Location = new Point(3, 7);
            SelectedICustomerLabel.Name = "SelectedICustomerLabel";
            SelectedICustomerLabel.Size = new Size(144, 20);
            SelectedICustomerLabel.TabIndex = 0;
            SelectedICustomerLabel.Text = "Selected Customer";
            // 
            // CustomerslistBox
            // 
            CustomerslistBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CustomerslistBox.FormattingEnabled = true;
            CustomerslistBox.IntegralHeight = false;
            CustomerslistBox.Location = new Point(3, 30);
            CustomerslistBox.Name = "CustomerslistBox";
            CustomerslistBox.Size = new Size(308, 505);
            CustomerslistBox.TabIndex = 1;
            // 
            // CustomerssLabel
            // 
            CustomerssLabel.AutoSize = true;
            CustomerssLabel.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CustomerssLabel.Location = new Point(8, 7);
            CustomerssLabel.Name = "CustomerssLabel";
            CustomerssLabel.Size = new Size(86, 20);
            CustomerssLabel.TabIndex = 0;
            CustomerssLabel.Text = "Customers";
            // 
            // AddButton
            // 
            AddButton.BackColor = SystemColors.ButtonShadow;
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 3);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(96, 44);
            AddButton.TabIndex = 0;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = false;
            // 
            // RemoveButton
            // 
            RemoveButton.BackColor = SystemColors.ButtonShadow;
            RemoveButton.Dock = DockStyle.Fill;
            RemoveButton.Location = new Point(105, 3);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(96, 44);
            RemoveButton.TabIndex = 1;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = false;
            // 
            // ButtonTableLayoutPanel
            // 
            ButtonTableLayoutPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ButtonTableLayoutPanel.ColumnCount = 3;
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.Controls.Add(AddButton, 0, 0);
            ButtonTableLayoutPanel.Controls.Add(RemoveButton, 1, 0);
            ButtonTableLayoutPanel.Location = new Point(3, 541);
            ButtonTableLayoutPanel.Name = "ButtonTableLayoutPanel";
            ButtonTableLayoutPanel.RowCount = 1;
            ButtonTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ButtonTableLayoutPanel.Size = new Size(308, 50);
            ButtonTableLayoutPanel.TabIndex = 2;
            // 
            // LeftPanel
            // 
            LeftPanel.BackColor = SystemColors.Control;
            LeftPanel.Controls.Add(ButtonTableLayoutPanel);
            LeftPanel.Controls.Add(CustomerslistBox);
            LeftPanel.Controls.Add(CustomerssLabel);
            LeftPanel.Dock = DockStyle.Fill;
            LeftPanel.Location = new Point(3, 3);
            LeftPanel.Name = "LeftPanel";
            LeftPanel.Size = new Size(314, 594);
            LeftPanel.TabIndex = 0;
            // 
            // RightPanel
            // 
            RightPanel.BackColor = SystemColors.Control;
            RightPanel.Controls.Add(AddressTextBox);
            RightPanel.Controls.Add(AddressLabel);
            RightPanel.Controls.Add(FullNameTextBox);
            RightPanel.Controls.Add(FullNameLabel);
            RightPanel.Controls.Add(IdLabel);
            RightPanel.Controls.Add(IdTextBox);
            RightPanel.Controls.Add(SelectedICustomerLabel);
            RightPanel.Dock = DockStyle.Fill;
            RightPanel.Location = new Point(323, 3);
            RightPanel.Name = "RightPanel";
            RightPanel.Size = new Size(474, 594);
            RightPanel.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel1.Controls.Add(LeftPanel, 0, 0);
            tableLayoutPanel1.Controls.Add(RightPanel, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(800, 600);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // CustomersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "CustomersTab";
            Size = new Size(800, 600);
            ButtonTableLayoutPanel.ResumeLayout(false);
            LeftPanel.ResumeLayout(false);
            LeftPanel.PerformLayout();
            RightPanel.ResumeLayout(false);
            RightPanel.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox AddressTextBox;
        private Label AddressLabel;
        private TextBox FullNameTextBox;
        private Label FullNameLabel;
        private Label IdLabel;
        private TextBox IdTextBox;
        private Label SelectedICustomerLabel;
        private ListBox CustomerslistBox;
        private Label CustomerssLabel;
        private Button AddButton;
        private Button RemoveButton;
        private TableLayoutPanel ButtonTableLayoutPanel;
        private Panel LeftPanel;
        private Panel RightPanel;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
