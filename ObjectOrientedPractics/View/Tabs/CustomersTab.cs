using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.View.Forms;
using ObjectOrientedPractics.Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Вкладка управления списком покупателей.
    /// </summary>
    public partial class CustomersTab : UserControl
    {
        /// <summary>
        /// Список покупателей.
        /// </summary>
        private List<Customer> _customers = new List<Customer>();

        /// <summary>
        /// Событие изменения списка или данных покупателей.
        /// </summary>
        public event EventHandler<EventArgs> CustomersChanged;

        /// <summary>
        /// Выбранный покупатель.
        /// </summary>
        private Customer _currentCustomer;

        /// <summary>
        /// Возвращает и задает список покупателей вкладки.
        /// </summary>
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public List<Customer> Customers
        {
            get => _customers;
            set
            {
                _customers = value;
                CustomerslistBox.Items.Clear();

                if (_customers != null)
                {
                    foreach (var customer in _customers)
                    {
                        CustomerslistBox.Items.Add(customer.Fullname);
                    }
                }
            }
        }

        /// <summary>
        /// Создает экземпляр вкладки <see cref="CustomersTab"/>.
        /// </summary>
        public CustomersTab()
        {
            InitializeComponent();

            IdTextBox.ReadOnly = true;

            AddButton.Click += AddButton_Click;
            RemoveButton.Click += RemoveButton_Click;
            CustomerslistBox.SelectedIndexChanged += CustomerslistBox_SelectedIndexChanged;
            FullNameTextBox.TextChanged += FullNameTextBox_TextChanged;
            IsPriorityCheckBox.CheckedChanged += IsPriorityCheckBox_CheckedChanged;
            AddDiscountButton.Click += AddDiscountButton_Click;
            RemoveDiscountButton.Click += RemoveDiscountButton_Click;
        }

        /// <summary>
        /// Обработчик нажатия кнопки добавления процентной скидки покупателю.
        /// </summary>
        private void AddDiscountButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            using (AddDiscountForm form = new AddDiscountForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    PercentDiscount newDiscount = new PercentDiscount(form.SelectedCategory);
                    _currentCustomer.Discounts.Add(newDiscount);
                    UpdateDiscountsListBox();
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки удаления выбранной скидки покупателя.
        /// </summary>
        private void RemoveDiscountButton_Click(object sender, EventArgs e)
        {
            int index = DiscountsListBox.SelectedIndex;

            // Нельзя удалять накопительную скидку (она всегда под индексом 0)
            if (_currentCustomer == null || index <= 0) return;

            _currentCustomer.Discounts.RemoveAt(index);
            UpdateDiscountsListBox();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            _currentCustomer = new Customer(
                "Покупатель " + (_customers.Count + 1),
                new Address()
            );

            _customers.Add(_currentCustomer);
            CustomerslistBox.Items.Add(_currentCustomer.Fullname);
            CustomerslistBox.SelectedIndex = _customers.Count - 1;
            CustomersChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обновляет список скидок выбранного покупателя в интерфейсе.
        /// </summary>
        private void UpdateDiscountsListBox()
        {
            DiscountsListBox.Items.Clear();

            if (_currentCustomer == null) return;

            foreach (var discount in _currentCustomer.Discounts)
            {
                DiscountsListBox.Items.Add(discount.Info);
            }
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            int index = CustomerslistBox.SelectedIndex;
            if (index == -1) return;

            _customers.RemoveAt(index);
            CustomerslistBox.Items.RemoveAt(index);
            _currentCustomer = null;

            IdTextBox.Text = "";
            FullNameTextBox.Text = "";
            AddressControl.Address = null;
            IsPriorityCheckBox.Checked = false;
            DiscountsListBox.Items.Clear();
            CustomersChanged?.Invoke(this, EventArgs.Empty);
        }

        private void CustomerslistBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomerslistBox.SelectedIndex == -1) return;

            _currentCustomer = _customers[CustomerslistBox.SelectedIndex];

            IdTextBox.Text = _currentCustomer.Id.ToString();
            FullNameTextBox.Text = _currentCustomer.Fullname;
            AddressControl.Address = _currentCustomer.Address;
            IsPriorityCheckBox.Checked = _currentCustomer.IsPriority;
            UpdateDiscountsListBox();
        }

        private void FullNameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            try
            {
                _currentCustomer.Fullname = FullNameTextBox.Text;
                CustomerslistBox.Items[CustomerslistBox.SelectedIndex] = _currentCustomer.Fullname;
                CustomersChanged?.Invoke(this, EventArgs.Empty);
            }
            catch
            {
                // Игнорируем некорректную длину имени
            }
        }

        /// <summary>
        /// Обработчик изменения флага приоритетности покупателя.
        /// </summary>
        private void IsPriorityCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            _currentCustomer.IsPriority = IsPriorityCheckBox.Checked;
            CustomersChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}