namespace ObjectOrientedPractics.View.Tabs
{
    partial class OrdersTab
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
            Model.Address address2 = new Model.Address();
            tableLayoutPanel1 = new TableLayoutPanel();
            LeftPanel = new Panel();
            OrdersDataGridView = new DataGridView();
            OrdersLabel = new Label();
            RightPanel = new Panel();
            IdColumn = new DataGridViewTextBoxColumn();
            CreatedColumn = new DataGridViewTextBoxColumn();
            StatusColumn = new DataGridViewTextBoxColumn();
            FullNameColumn = new DataGridViewTextBoxColumn();
            AddressColumn = new DataGridViewTextBoxColumn();
            AmountColumn = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            IdTextBox = new TextBox();
            CreatedTextBox = new TextBox();
            StatusComboBox = new ComboBox();
            AddressControl = new ObjectOrientedPractics.View.Controls.AddressControl();
            label5 = new Label();
            OrderItemsListBox = new ListBox();
            AmountDigitLabel = new Label();
            AmountLabel = new Label();
            tableLayoutPanel1.SuspendLayout();
            LeftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).BeginInit();
            RightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(LeftPanel, 0, 0);
            tableLayoutPanel1.Controls.Add(RightPanel, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1815, 777);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // LeftPanel
            // 
            LeftPanel.Controls.Add(OrdersDataGridView);
            LeftPanel.Controls.Add(OrdersLabel);
            LeftPanel.Dock = DockStyle.Fill;
            LeftPanel.Location = new Point(3, 3);
            LeftPanel.Name = "LeftPanel";
            LeftPanel.Size = new Size(901, 771);
            LeftPanel.TabIndex = 0;
            // 
            // OrdersDataGridView
            // 
            OrdersDataGridView.AllowUserToAddRows = false;
            OrdersDataGridView.AllowUserToDeleteRows = false;
            OrdersDataGridView.AllowUserToResizeColumns = false;
            OrdersDataGridView.AllowUserToResizeRows = false;
            OrdersDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OrdersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            OrdersDataGridView.Columns.AddRange(new DataGridViewColumn[] { IdColumn, CreatedColumn, StatusColumn, FullNameColumn, AddressColumn, AmountColumn });
            OrdersDataGridView.Location = new Point(3, 23);
            OrdersDataGridView.MultiSelect = false;
            OrdersDataGridView.Name = "OrdersDataGridView";
            OrdersDataGridView.ReadOnly = true;
            OrdersDataGridView.RowHeadersVisible = false;
            OrdersDataGridView.RowHeadersWidth = 51;
            OrdersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            OrdersDataGridView.Size = new Size(895, 745);
            OrdersDataGridView.TabIndex = 1;
            OrdersDataGridView.CellContentClick += OrdersDataGridView_CellContentClick;
            // 
            // OrdersLabel
            // 
            OrdersLabel.AutoSize = true;
            OrdersLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            OrdersLabel.Location = new Point(3, 0);
            OrdersLabel.Name = "OrdersLabel";
            OrdersLabel.Size = new Size(56, 20);
            OrdersLabel.TabIndex = 0;
            OrdersLabel.Text = "Orders";
            // 
            // RightPanel
            // 
            RightPanel.Controls.Add(AmountDigitLabel);
            RightPanel.Controls.Add(AmountLabel);
            RightPanel.Controls.Add(OrderItemsListBox);
            RightPanel.Controls.Add(label5);
            RightPanel.Controls.Add(AddressControl);
            RightPanel.Controls.Add(StatusComboBox);
            RightPanel.Controls.Add(CreatedTextBox);
            RightPanel.Controls.Add(IdTextBox);
            RightPanel.Controls.Add(label4);
            RightPanel.Controls.Add(label3);
            RightPanel.Controls.Add(label2);
            RightPanel.Controls.Add(label1);
            RightPanel.Dock = DockStyle.Fill;
            RightPanel.Location = new Point(910, 3);
            RightPanel.Name = "RightPanel";
            RightPanel.Size = new Size(902, 771);
            RightPanel.TabIndex = 1;
            // 
            // IdColumn
            // 
            IdColumn.HeaderText = "HeaderText";
            IdColumn.MinimumWidth = 6;
            IdColumn.Name = "IdColumn";
            IdColumn.ReadOnly = true;
            IdColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            IdColumn.Width = 125;
            // 
            // CreatedColumn
            // 
            CreatedColumn.HeaderText = "Created";
            CreatedColumn.MinimumWidth = 6;
            CreatedColumn.Name = "CreatedColumn";
            CreatedColumn.ReadOnly = true;
            CreatedColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            CreatedColumn.Width = 125;
            // 
            // StatusColumn
            // 
            StatusColumn.HeaderText = "Order Status";
            StatusColumn.MinimumWidth = 6;
            StatusColumn.Name = "StatusColumn";
            StatusColumn.ReadOnly = true;
            StatusColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            StatusColumn.Width = 125;
            // 
            // FullNameColumn
            // 
            FullNameColumn.HeaderText = "Customer Full Name";
            FullNameColumn.MinimumWidth = 6;
            FullNameColumn.Name = "FullNameColumn";
            FullNameColumn.ReadOnly = true;
            FullNameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            FullNameColumn.Width = 125;
            // 
            // AddressColumn
            // 
            AddressColumn.HeaderText = "Delivery Address";
            AddressColumn.MinimumWidth = 6;
            AddressColumn.Name = "AddressColumn";
            AddressColumn.ReadOnly = true;
            AddressColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            AddressColumn.Width = 125;
            // 
            // AmountColumn
            // 
            AmountColumn.HeaderText = "Amount";
            AmountColumn.MinimumWidth = 6;
            AmountColumn.Name = "AmountColumn";
            AmountColumn.ReadOnly = true;
            AmountColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            AmountColumn.Width = 125;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 1;
            label1.Text = "Selected Order";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(3, 47);
            label2.Name = "label2";
            label2.Size = new Size(27, 20);
            label2.TabIndex = 2;
            label2.Text = "ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(0, 78);
            label3.Name = "label3";
            label3.Size = new Size(64, 20);
            label3.TabIndex = 3;
            label3.Text = "Created:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(3, 115);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 4;
            label4.Text = "Status:";
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(181, 44);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(215, 27);
            IdTextBox.TabIndex = 5;
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Location = new Point(181, 75);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.ReadOnly = true;
            CreatedTextBox.Size = new Size(215, 27);
            CreatedTextBox.TabIndex = 7;
            // 
            // StatusComboBox
            // 
            StatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(181, 112);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(215, 28);
            StatusComboBox.TabIndex = 8;
            // 
            // AddressControl
            // 
            address2.Apartment = "";
            address2.Building = "";
            address2.City = "";
            address2.Country = "";
            address2.Index = 100000;
            address2.Street = "";
            AddressControl.Address = address2;
            AddressControl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            AddressControl.Location = new Point(3, 166);
            AddressControl.Name = "AddressControl";
            AddressControl.Size = new Size(1129, 260);
            AddressControl.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label5.Location = new Point(3, 373);
            label5.Name = "label5";
            label5.Size = new Size(93, 20);
            label5.TabIndex = 10;
            label5.Text = "Order Items";
            // 
            // OrderItemsListBox
            // 
            OrderItemsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OrderItemsListBox.FormattingEnabled = true;
            OrderItemsListBox.Location = new Point(3, 395);
            OrderItemsListBox.Name = "OrderItemsListBox";
            OrderItemsListBox.Size = new Size(896, 104);
            OrderItemsListBox.TabIndex = 11;
            // 
            // AmountDigitLabel
            // 
            AmountDigitLabel.AutoSize = true;
            AmountDigitLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountDigitLabel.Location = new Point(826, 550);
            AmountDigitLabel.Name = "AmountDigitLabel";
            AmountDigitLabel.Size = new Size(73, 38);
            AmountDigitLabel.TabIndex = 13;
            AmountDigitLabel.Text = "0,00\r\n";
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(819, 517);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(80, 23);
            AmountLabel.TabIndex = 12;
            AmountLabel.Text = "Amount:\r\n";
            // 
            // OrdersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "OrdersTab";
            Size = new Size(1815, 777);
            tableLayoutPanel1.ResumeLayout(false);
            LeftPanel.ResumeLayout(false);
            LeftPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).EndInit();
            RightPanel.ResumeLayout(false);
            RightPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel LeftPanel;
        private DataGridView OrdersDataGridView;
        private Label OrdersLabel;
        private Panel RightPanel;
        private DataGridViewTextBoxColumn IdColumn;
        private DataGridViewTextBoxColumn CreatedColumn;
        private DataGridViewTextBoxColumn StatusColumn;
        private DataGridViewTextBoxColumn FullNameColumn;
        private DataGridViewTextBoxColumn AddressColumn;
        private DataGridViewTextBoxColumn AmountColumn;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Controls.AddressControl AddressControl;
        private ComboBox StatusComboBox;
        private TextBox CreatedTextBox;
        private TextBox IdTextBox;
        private ListBox OrderItemsListBox;
        private Label label5;
        private Label AmountDigitLabel;
        private Label AmountLabel;
    }
}
