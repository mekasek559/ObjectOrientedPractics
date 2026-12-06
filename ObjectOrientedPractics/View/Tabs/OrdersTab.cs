using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model.Orders;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Вкладка управления заказами.
    /// </summary>
    public partial class OrdersTab : UserControl
    {
        /// <summary>
        /// Список покупателей.
        /// </summary>
        private List<Customer> _customers;

        /// <summary>
        /// Общий список всех заказов всех покупателей.
        /// </summary>
        private List<Order> _orders = new List<Order>();

        /// <summary>
        /// Текущий выбранный заказ.
        /// </summary>
        private Order _currentOrder;

        /// <summary>
        /// Доступные диапазоны времени доставки.
        /// </summary>
        private readonly string[] _deliveryTimes =
        {
            "9:00-11:00",
            "11:00-13:00",
            "13:00-15:00",
            "15:00-17:00",
            "17:00-19:00",
            "19:00-21:00"
        };

        /// <summary>
        /// Текущий выбранный приоритетный заказ.
        /// </summary>
        private PriorityOrder _selectedPriorityOrder;

        /// <summary>
        /// Возвращает и задает список покупателей.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Customer> Customers
        {
            get => _customers;
            set
            {
                _customers = value;
                RefreshData();
            }
        }

        /// <summary>
        /// Создает экземпляр вкладки <see cref="OrdersTab"/>.
        /// </summary>
        public OrdersTab()
        {
            InitializeComponent();

            // Исправляем заголовок первого столбца, если в дизайнере осталось "HeaderText"
            IdColumn.HeaderText = "Id";

            // Делаем адрес и список товаров доступными только для чтения
            AddressControl.Enabled = false;

            // Заполняем выпадающий список статусов заказа
            StatusComboBox.DataSource = Enum.GetValues(typeof(OrderStatus));
            StatusComboBox.SelectedIndex = -1;
            StatusComboBox.Enabled = false;

            // Подписка на события выбора строки в таблице и смены статуса
            OrdersDataGridView.SelectionChanged += OrdersDataGridView_SelectionChanged;
            StatusComboBox.SelectedIndexChanged += StatusComboBox_SelectedIndexChanged;

            DeliveryTimeComboBox.Items.AddRange(_deliveryTimes);
            DeliveryTimeComboBox.SelectedIndex = -1;
            PriorityOptionsPanel.Visible = false;

            DeliveryTimeComboBox.SelectedIndexChanged += DeliveryTimeComboBox_SelectedIndexChanged;
        }

        /// <summary>
        /// Обновляет данные вкладки заказов.
        /// </summary>
        public void RefreshData()
        {
            UpdateOrders();
        }

        /// <summary>
        /// Собирает заказы всех покупателей и заполняет таблицу DataGridView.
        /// </summary>
        private void UpdateOrders()
        {
            _orders.Clear();
            OrdersDataGridView.Rows.Clear();

            if (_customers == null) return;

            foreach (var customer in _customers)
            {
                string fullAddress = $"{customer.Address.Index}, {customer.Address.Country}, " +
                                     $"{customer.Address.City}, {customer.Address.Street}, " +
                                     $"{customer.Address.Building}, {customer.Address.Apartment}";

                foreach (var order in customer.Orders)
                {
                    _orders.Add(order);

                    OrdersDataGridView.Rows.Add(
                        order.Id,
                        order.Date.ToString("dd.MM.yyyy HH:mm"),
                        order.Status,
                        customer.Fullname,
                        fullAddress,
                        order.Amount.ToString("F2"),
                        order.Total.ToString("F2")
                    );
                }
            }

            if (_orders.Count == 0)
            {
                ClearOrderInfo();
            }
        }

        /// <summary>
        /// Очищает правую панель информации о заказе.
        /// </summary>
        private void ClearOrderInfo()
        {
            _currentOrder = null;
            IdTextBox.Text = string.Empty;
            CreatedTextBox.Text = string.Empty;
            StatusComboBox.SelectedIndex = -1;
            StatusComboBox.Enabled = false;
            AddressControl.Address = null;
            OrderItemsListBox.Items.Clear();
            AmountDigitLabel.Text = "0,00";

            _selectedPriorityOrder = null;
            PriorityOptionsPanel.Visible = false;
            DeliveryTimeComboBox.SelectedIndex = -1;
            TotalDigitLabel.Text = "0,00";
        }

        // Выбор заказа в таблице
        private void OrdersDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (OrdersDataGridView.SelectedRows.Count == 0)
            {
                ClearOrderInfo();
                return;
            }

            int index = OrdersDataGridView.SelectedRows[0].Index;
            if (index < 0 || index >= _orders.Count)
            {
                ClearOrderInfo();
                return;
            }

            if (_currentOrder is PriorityOrder priorityOrder)
            {
                _selectedPriorityOrder = priorityOrder;
                PriorityOptionsPanel.Visible = true;
                DeliveryTimeComboBox.SelectedItem = _selectedPriorityOrder.DeliveryTime;
            }
            else
            {
                _selectedPriorityOrder = null;
                PriorityOptionsPanel.Visible = false;
                DeliveryTimeComboBox.SelectedIndex = -1;
            }

            _currentOrder = _orders[index];

            IdTextBox.Text = _currentOrder.Id.ToString();
            CreatedTextBox.Text = _currentOrder.Date.ToString("dd.MM.yyyy HH:mm");
            StatusComboBox.Enabled = true;
            StatusComboBox.SelectedItem = _currentOrder.Status;
            AddressControl.Address = _currentOrder.Address;

            OrderItemsListBox.Items.Clear();
            foreach (var item in _currentOrder.Items)
            {
                OrderItemsListBox.Items.Add(item.Name);
            }

            AmountDigitLabel.Text = _currentOrder.Amount.ToString("F2");
            TotalDigitLabel.Text = _currentOrder.Total.ToString("F2");
        }

        // Изменение статуса заказа в выпадающем списке
        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentOrder == null || StatusComboBox.SelectedIndex == -1) return;

            _currentOrder.Status = (OrderStatus)StatusComboBox.SelectedItem;

            if (OrdersDataGridView.SelectedRows.Count > 0)
            {
                int index = OrdersDataGridView.SelectedRows[0].Index;
                OrdersDataGridView.Rows[index].Cells[2].Value = _currentOrder.Status;
            }
        }

        // Пустой метод для события, привязанного в OrdersTab.Designer.cs
        private void OrdersDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void RightPanel_Paint(object sender, PaintEventArgs e)
        {

        }
        /// <summary>
        /// Обработчик изменения времени доставки для приоритетного заказа.
        /// </summary>
        private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_selectedPriorityOrder == null || DeliveryTimeComboBox.SelectedIndex == -1) return;

            _selectedPriorityOrder.DeliveryTime = DeliveryTimeComboBox.SelectedItem.ToString();
        }
    }
}