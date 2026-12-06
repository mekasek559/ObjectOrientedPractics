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
            tableLayoutPanel1 = new TableLayoutPanel();
            LeftPanel = new Panel();
            OrdersDataGridView = new DataGridView();
            OrdersLabel = new Label();
            RightPanel = new Panel();
            PriorityOptionsPanel = new Panel();
            DeliveryTimeComboBox = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            AmountDigitLabel = new Label();
            AmountLabel = new Label();
            OrderItemsListBox = new ListBox();
            label5 = new Label();
            AddressControl = new ObjectOrientedPractics.View.Controls.AddressControl();
            StatusComboBox = new ComboBox();
            CreatedTextBox = new TextBox();
            IdTextBox = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            IdColumn = new DataGridViewTextBoxColumn();
            CreatedColumn = new DataGridViewTextBoxColumn();
            StatusColumn = new DataGridViewTextBoxColumn();
            FullNameColumn = new DataGridViewTextBoxColumn();
            AddressColumn = new DataGridViewTextBoxColumn();
            AmountColumn = new DataGridViewTextBoxColumn();
            TotalColumn = new DataGridViewTextBoxColumn();
            label8 = new Label();
            TotalDigitLabel = new Label();
            tableLayoutPanel1.SuspendLayout();
            LeftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).BeginInit();
            RightPanel.SuspendLayout();
            PriorityOptionsPanel.SuspendLayout();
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
            OrdersDataGridView.Columns.AddRange(new DataGridViewColumn[] { IdColumn, CreatedColumn, StatusColumn, FullNameColumn, AddressColumn, AmountColumn, TotalColumn });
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
            RightPanel.Controls.Add(TotalDigitLabel);
            RightPanel.Controls.Add(label8);
            RightPanel.Controls.Add(PriorityOptionsPanel);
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
            RightPanel.Paint += RightPanel_Paint;
            // 
            // PriorityOptionsPanel
            // 
            PriorityOptionsPanel.Controls.Add(DeliveryTimeComboBox);
            PriorityOptionsPanel.Controls.Add(label6);
            PriorityOptionsPanel.Controls.Add(label7);
            PriorityOptionsPanel.Location = new Point(444, 3);
            PriorityOptionsPanel.Name = "PriorityOptionsPanel";
            PriorityOptionsPanel.Size = new Size(370, 143);
            PriorityOptionsPanel.TabIndex = 14;
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            DeliveryTimeComboBox.FormattingEnabled = true;
            DeliveryTimeComboBox.Location = new Point(130, 55);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(215, 28);
            DeliveryTimeComboBox.TabIndex = 29;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(7, 58);
            label6.Name = "label6";
            label6.Size = new Size(103, 20);
            label6.TabIndex = 28;
            label6.Text = "Delivery Time:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label7.Location = new Point(7, 11);
            label7.Name = "label7";
            label7.Size = new Size(120, 20);
            label7.TabIndex = 27;
            label7.Text = "Priority Options";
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
            // OrderItemsListBox
            // 
            OrderItemsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OrderItemsListBox.FormattingEnabled = true;
            OrderItemsListBox.Location = new Point(3, 395);
            OrderItemsListBox.Name = "OrderItemsListBox";
            OrderItemsListBox.Size = new Size(896, 104);
            OrderItemsListBox.TabIndex = 11;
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
            // AddressControl
            // 
            AddressControl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            AddressControl.Location = new Point(3, 166);
            AddressControl.Name = "AddressControl";
            AddressControl.Size = new Size(1129, 260);
            AddressControl.TabIndex = 9;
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
            // CreatedTextBox
            // 
            CreatedTextBox.Location = new Point(181, 75);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.ReadOnly = true;
            CreatedTextBox.Size = new Size(215, 27);
            CreatedTextBox.TabIndex = 7;
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(181, 44);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(215, 27);
            IdTextBox.TabIndex = 5;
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
            // TotalColumn
            // 
            TotalColumn.HeaderText = "Total";
            TotalColumn.MinimumWidth = 6;
            TotalColumn.Name = "TotalColumn";
            TotalColumn.ReadOnly = true;
            TotalColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            TotalColumn.Width = 125;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label8.Location = new Point(838, 609);
            label8.Name = "label8";
            label8.Size = new Size(54, 23);
            label8.TabIndex = 15;
            label8.Text = "Total:";
            // 
            // TotalDigitLabel
            // 
            TotalDigitLabel.AutoSize = true;
            TotalDigitLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TotalDigitLabel.Location = new Point(826, 647);
            TotalDigitLabel.Name = "TotalDigitLabel";
            TotalDigitLabel.Size = new Size(73, 38);
            TotalDigitLabel.TabIndex = 16;
            TotalDigitLabel.Text = "0,00";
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
            PriorityOptionsPanel.ResumeLayout(false);
            PriorityOptionsPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel LeftPanel;
        private DataGridView OrdersDataGridView;
        private Label OrdersLabel;
        private Panel RightPanel;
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
        private Panel PriorityOptionsPanel;
        private ComboBox DeliveryTimeComboBox;
        private Label label6;
        private Label label7;
        private DataGridViewTextBoxColumn IdColumn;
        private DataGridViewTextBoxColumn CreatedColumn;
        private DataGridViewTextBoxColumn StatusColumn;
        private DataGridViewTextBoxColumn FullNameColumn;
        private DataGridViewTextBoxColumn AddressColumn;
        private DataGridViewTextBoxColumn AmountColumn;
        private DataGridViewTextBoxColumn TotalColumn;
        private Label label8;
        private Label TotalDigitLabel;
    }
}
