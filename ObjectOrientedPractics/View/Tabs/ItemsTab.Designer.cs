namespace ObjectOrientedPractics.View.Tabs
{
    partial class ItemsTab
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
            ButtonTableLayoutPanel = new TableLayoutPanel();
            AddButton = new Button();
            RemoveButton = new Button();
            ItemslistBox = new ListBox();
            ItemsLabel = new Label();
            RightPanel = new Panel();
            DescriptionTextBox = new TextBox();
            DescriptionLabel = new Label();
            NameTextBox = new TextBox();
            NameLabel = new Label();
            CostLabel = new Label();
            IdLabel = new Label();
            CostTextBox = new TextBox();
            IdTextBox = new TextBox();
            SelectedItemLabel = new Label();
            tableLayoutPanel1.SuspendLayout();
            LeftPanel.SuspendLayout();
            ButtonTableLayoutPanel.SuspendLayout();
            RightPanel.SuspendLayout();
            SuspendLayout();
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
            tableLayoutPanel1.TabIndex = 0;
            // 
            // LeftPanel
            // 
            LeftPanel.BackColor = SystemColors.Control;
            LeftPanel.Controls.Add(ButtonTableLayoutPanel);
            LeftPanel.Controls.Add(ItemslistBox);
            LeftPanel.Controls.Add(ItemsLabel);
            LeftPanel.Dock = DockStyle.Fill;
            LeftPanel.Location = new Point(3, 3);
            LeftPanel.Name = "LeftPanel";
            LeftPanel.Size = new Size(314, 594);
            LeftPanel.TabIndex = 0;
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
            // ItemslistBox
            // 
            ItemslistBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ItemslistBox.FormattingEnabled = true;
            ItemslistBox.IntegralHeight = false;
            ItemslistBox.Location = new Point(3, 30);
            ItemslistBox.Name = "ItemslistBox";
            ItemslistBox.Size = new Size(308, 505);
            ItemslistBox.TabIndex = 1;
            // 
            // ItemsLabel
            // 
            ItemsLabel.AutoSize = true;
            ItemsLabel.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ItemsLabel.Location = new Point(8, 7);
            ItemsLabel.Name = "ItemsLabel";
            ItemsLabel.Size = new Size(49, 20);
            ItemsLabel.TabIndex = 0;
            ItemsLabel.Text = "Items";
            ItemsLabel.Click += label1_Click;
            // 
            // RightPanel
            // 
            RightPanel.BackColor = SystemColors.Control;
            RightPanel.Controls.Add(DescriptionTextBox);
            RightPanel.Controls.Add(DescriptionLabel);
            RightPanel.Controls.Add(NameTextBox);
            RightPanel.Controls.Add(NameLabel);
            RightPanel.Controls.Add(CostLabel);
            RightPanel.Controls.Add(IdLabel);
            RightPanel.Controls.Add(CostTextBox);
            RightPanel.Controls.Add(IdTextBox);
            RightPanel.Controls.Add(SelectedItemLabel);
            RightPanel.Dock = DockStyle.Fill;
            RightPanel.Location = new Point(323, 3);
            RightPanel.Name = "RightPanel";
            RightPanel.Size = new Size(474, 594);
            RightPanel.TabIndex = 1;
            RightPanel.Paint += panel2_Paint;
            // 
            // DescriptionTextBox
            // 
            DescriptionTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DescriptionTextBox.BackColor = SystemColors.Control;
            DescriptionTextBox.BorderStyle = BorderStyle.FixedSingle;
            DescriptionTextBox.Location = new Point(3, 256);
            DescriptionTextBox.MaximumSize = new Size(700, 160);
            DescriptionTextBox.Multiline = true;
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.Size = new Size(468, 160);
            DescriptionTextBox.TabIndex = 8;
            // 
            // DescriptionLabel
            // 
            DescriptionLabel.AutoSize = true;
            DescriptionLabel.Location = new Point(8, 233);
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.Size = new Size(88, 20);
            DescriptionLabel.TabIndex = 7;
            DescriptionLabel.Text = "Description:";
            DescriptionLabel.Click += label6_Click;
            // 
            // NameTextBox
            // 
            NameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            NameTextBox.BackColor = SystemColors.Control;
            NameTextBox.BorderStyle = BorderStyle.FixedSingle;
            NameTextBox.Location = new Point(3, 121);
            NameTextBox.MaximumSize = new Size(700, 92);
            NameTextBox.Multiline = true;
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(468, 92);
            NameTextBox.TabIndex = 6;
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(8, 98);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(52, 20);
            NameLabel.TabIndex = 5;
            NameLabel.Text = "Name:";
            NameLabel.Click += label5_Click;
            // 
            // CostLabel
            // 
            CostLabel.AutoSize = true;
            CostLabel.Location = new Point(8, 66);
            CostLabel.Name = "CostLabel";
            CostLabel.Size = new Size(41, 20);
            CostLabel.TabIndex = 4;
            CostLabel.Text = "Cost:";
            CostLabel.Click += label4_Click;
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(8, 33);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(25, 20);
            IdLabel.TabIndex = 3;
            IdLabel.Text = "Id:";
            // 
            // CostTextBox
            // 
            CostTextBox.BackColor = SystemColors.Control;
            CostTextBox.BorderStyle = BorderStyle.FixedSingle;
            CostTextBox.Location = new Point(92, 63);
            CostTextBox.Name = "CostTextBox";
            CostTextBox.Size = new Size(159, 27);
            CostTextBox.TabIndex = 2;
            // 
            // IdTextBox
            // 
            IdTextBox.BackColor = SystemColors.Control;
            IdTextBox.BorderStyle = BorderStyle.FixedSingle;
            IdTextBox.Location = new Point(92, 30);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(159, 27);
            IdTextBox.TabIndex = 1;
            // 
            // SelectedItemLabel
            // 
            SelectedItemLabel.AutoSize = true;
            SelectedItemLabel.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            SelectedItemLabel.Location = new Point(3, 7);
            SelectedItemLabel.Name = "SelectedItemLabel";
            SelectedItemLabel.Size = new Size(107, 20);
            SelectedItemLabel.TabIndex = 0;
            SelectedItemLabel.Text = "Selected Item";
            // 
            // ItemsTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "ItemsTab";
            Size = new Size(800, 600);
            Load += ItemsTab_Load;
            tableLayoutPanel1.ResumeLayout(false);
            LeftPanel.ResumeLayout(false);
            LeftPanel.PerformLayout();
            ButtonTableLayoutPanel.ResumeLayout(false);
            RightPanel.ResumeLayout(false);
            RightPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel LeftPanel;
        private Label ItemsLabel;
        private Panel RightPanel;
        private ListBox ItemslistBox;
        private TableLayoutPanel ButtonTableLayoutPanel;
        private Button AddButton;
        private Button RemoveButton;
        private TextBox CostTextBox;
        private TextBox IdTextBox;
        private Label SelectedItemLabel;
        private Label CostLabel;
        private Label IdLabel;
        private TextBox NameTextBox;
        private Label NameLabel;
        private TextBox DescriptionTextBox;
        private Label DescriptionLabel;
    }
}
