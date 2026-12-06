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
    /// Вкладка для тестирования работы с приоритетным заказом.
    /// </summary>
    public partial class PriorityOrdersTab : UserControl
    {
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
        /// Генератор случайных чисел для выбора товара.
        /// </summary>
        private readonly Random _random = new Random();

        /// <summary>
        /// Текущий приоритетный заказ.
        /// </summary>
        private PriorityOrder _priorityOrder;

        /// <summary>
        /// Список всех товаров магазина.
        /// </summary>
        private List<Item> _items;

        /// <summary>
        /// Возвращает и задает список товаров магазина.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Item> Items
        {
            get => _items;
            set => _items = value;
        }

        /// <summary>
        /// Создает экземпляр вкладки <see cref="PriorityOrdersTab"/>.
        /// </summary>
        public PriorityOrdersTab()
        {
            InitializeComponent();

            StatusComboBox.DataSource = Enum.GetValues(typeof(OrderStatus));
            DeliveryTimeComboBox.Items.AddRange(_deliveryTimes);

            _priorityOrder = new PriorityOrder();
            UpdateOrderInfo();

            StatusComboBox.SelectedIndexChanged += StatusComboBox_SelectedIndexChanged;
            DeliveryTimeComboBox.SelectedIndexChanged += DeliveryTimeComboBox_SelectedIndexChanged;
            AddItemButton.Click += AddItemButton_Click;
            RemoveItemButton.Click += RemoveItemButton_Click;
            ClearOrderButton.Click += ClearOrderButton_Click;
        }

        /// <summary>
        /// Заполняет элементы управления данными текущего заказа.
        /// </summary>
        private void UpdateOrderInfo()
        {
            IdTextBox.Text = _priorityOrder.Id.ToString();
            CreatedTextBox.Text = _priorityOrder.Date.ToString("dd.MM.yyyy HH:mm");
            StatusComboBox.SelectedItem = _priorityOrder.Status;
            DeliveryTimeComboBox.SelectedItem = _priorityOrder.DeliveryTime;
            addressControl1.Address = _priorityOrder.Address;

            UpdateItemsListBox();
        }

        /// <summary>
        /// Обновляет список товаров в заказе и общую стоимость.
        /// </summary>
        private void UpdateItemsListBox()
        {
            OrderItemsListBox.Items.Clear();

            foreach (var item in _priorityOrder.Items)
            {
                OrderItemsListBox.Items.Add(item.Name);
            }

            AmountDigitLabel.Text = _priorityOrder.Amount.ToString("F2");
        }

        /// <summary>
        /// Обработчик изменения статуса заказа.
        /// </summary>
        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_priorityOrder == null || StatusComboBox.SelectedIndex == -1) return;

            _priorityOrder.Status = (OrderStatus)StatusComboBox.SelectedItem;
        }

        /// <summary>
        /// Обработчик изменения желаемого времени доставки.
        /// </summary>
        private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_priorityOrder == null || DeliveryTimeComboBox.SelectedIndex == -1) return;

            _priorityOrder.DeliveryTime = DeliveryTimeComboBox.SelectedItem.ToString();
        }

        /// <summary>
        /// Обработчик нажатия кнопки добавления случайного товара в заказ.
        /// </summary>
        private void AddItemButton_Click(object sender, EventArgs e)
        {
            Item itemToAdd;

            // Если в магазине уже есть товары — берем случайный оттуда, иначе создаем тестовый
            if (_items != null && _items.Count > 0)
            {
                itemToAdd = _items[_random.Next(_items.Count)];
            }
            else
            {
                itemToAdd = new Item(
                    "Тестовый товар " + _random.Next(1, 100),
                    "Описание",
                    _random.Next(100, 5000),
                    Category.Other
                );
            }

            _priorityOrder.Items.Add(itemToAdd);
            UpdateItemsListBox();
        }

        /// <summary>
        /// Обработчик нажатия кнопки удаления выбранного товара из заказа.
        /// </summary>
        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            int index = OrderItemsListBox.SelectedIndex;
            if (index == -1) return;

            _priorityOrder.Items.RemoveAt(index);
            UpdateItemsListBox();

            // Выделяем следующий элемент или последний, если удалили крайний
            if (_priorityOrder.Items.Count > 0)
            {
                OrderItemsListBox.SelectedIndex = Math.Min(index, _priorityOrder.Items.Count - 1);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки очистки заказа (пересоздает объект заказа).
        /// </summary>
        private void ClearOrderButton_Click(object sender, EventArgs e)
        {
            _priorityOrder = new PriorityOrder();
            UpdateOrderInfo();
        }
    }
}