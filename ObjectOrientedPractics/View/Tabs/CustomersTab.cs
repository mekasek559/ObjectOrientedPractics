using ObjectOrientedPractics.Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class CustomersTab : UserControl
    {
        // Список всех покупателей
        private List<Customer> _customers = new List<Customer>();

        // Текущий выбранный покупатель
        private Customer _currentCustomer;

        public CustomersTab()
        {
            InitializeComponent();

            // Поле ID делаем только для чтения
            IdTextBox.ReadOnly = true;

            // Привязываем кнопки и события
            AddButton.Click += AddButton_Click;
            RemoveButton.Click += RemoveButton_Click;
            CustomerslistBox.SelectedIndexChanged += CustomerslistBox_SelectedIndexChanged;

            FullNameTextBox.TextChanged += FullNameTextBox_TextChanged;
            AddressTextBox.TextChanged += AddressTextBox_TextChanged;
        }

        // Кнопка Add
        private void AddButton_Click(object sender, EventArgs e)
        {
            // Создаем нового покупателя с базовыми данными
            _currentCustomer = new Customer("Покупатель " + (_customers.Count + 1), "Адрес проживания");

            // Добавляем в список и в ListBox
            _customers.Add(_currentCustomer);
            CustomerslistBox.Items.Add(_currentCustomer.Fullname);

            // Выделяем добавленного покупателя
            CustomerslistBox.SelectedIndex = _customers.Count - 1;
        }

        // Кнопка Remove
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            int index = CustomerslistBox.SelectedIndex;

            // Если ничего не выбрано — выходим
            if (index == -1) return;

            // Удаляем из обоих списков
            _customers.RemoveAt(index);
            CustomerslistBox.Items.RemoveAt(index);
            _currentCustomer = null;

            // Очищаем текстовые поля
            IdTextBox.Text = "";
            FullNameTextBox.Text = "";
            AddressTextBox.Text = "";
        }

        // Выбор покупателя в списке слева
        private void CustomerslistBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomerslistBox.SelectedIndex == -1) return;

            // Запоминаем выбранного покупателя и выводим его данные
            _currentCustomer = _customers[CustomerslistBox.SelectedIndex];

            IdTextBox.Text = _currentCustomer.Id.ToString();
            FullNameTextBox.Text = _currentCustomer.Fullname;
            AddressTextBox.Text = _currentCustomer.Address;
        }

        // Изменение полного имени
        private void FullNameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            try
            {
                _currentCustomer.Fullname = FullNameTextBox.Text;

                // Обновляем строку в списке слева
                CustomerslistBox.Items[CustomerslistBox.SelectedIndex] = _currentCustomer.Fullname;
            }
            catch
            {
                // Если имя больше 200 символов — ошибка перехватывается
            }
        }

        // Изменение адреса
        private void AddressTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            try
            {
                _currentCustomer.Address = AddressTextBox.Text;
            }
            catch
            {
                // Если адрес больше 500 символов — ошибка перехватывается
            }
        }
    }
}