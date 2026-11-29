using ObjectOrientedPractics.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Вкладка управления корзинами покупателей.
    /// </summary>
    public partial class CartsTab : UserControl
    {
        /// <summary>
        /// Список всех товаров.
        /// </summary>
        private List<Item> _items;

        /// <summary>
        /// Список всех покупателей.
        /// </summary>
        private List<Customer> _customers;

        /// <summary>
        /// Текущий выбранный покупатель.
        /// </summary>
        private Customer CurrentCustomer { get; set; }

        /// <summary>
        /// Возвращает и задает список товаров.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Item> Items
        {
            get => _items;
            set
            {
                _items = value;
                RefreshData();
            }
        }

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
        /// Создает экземпляр вкладки <see cref="CartsTab"/>.
        /// </summary>
        public CartsTab()
        {
            InitializeComponent();

            CustomerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            CustomerComboBox.SelectedIndexChanged += CustomerComboBox_SelectedIndexChanged;
            AddToCartButton.Click += AddToCartButton_Click;
            RemoveItemButton.Click += RemoveItemButton_Click;
            ClearCartButton.Click += ClearCartButton_Click;
            CreateOrderButton.Click += CreateOrderButton_Click;
        }

        /// <summary>
        /// Обновляет списки товаров, покупателей и корзину на вкладке.
        /// </summary>
        public void RefreshData()
        {
            ItemsListBox.Items.Clear();
            if (_items != null)
            {
                foreach (var item in _items)
                {
                    ItemsListBox.Items.Add(item.Name);
                }
            }

            CustomerComboBox.Items.Clear();
            if (_customers != null)
            {
                foreach (var customer in _customers)
                {
                    CustomerComboBox.Items.Add(customer.Fullname);
                }
            }

            CustomerComboBox.SelectedIndex = -1;
            CurrentCustomer = null;
            UpdateCartListBox();
        }

        /// <summary>
        /// Обновляет список товаров в корзине и итоговую стоимость.
        /// </summary>
        private void UpdateCartListBox()
        {
            CartListBox.Items.Clear();

            if (CurrentCustomer == null)
            {
                AmountDigitLabel.Text = "0,00";
                return;
            }

            foreach (var item in CurrentCustomer.Cart.Items)
            {
                CartListBox.Items.Add(item.Name);
            }

            AmountDigitLabel.Text = CurrentCustomer.Cart.Amount.ToString("F2");
        }

        // Выбор покупателя в выпадающем списке
        private void CustomerComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = CustomerComboBox.SelectedIndex;

            if (index == -1)
            {
                CurrentCustomer = null;
            }
            else
            {
                CurrentCustomer = _customers[index];
            }

            UpdateCartListBox();
        }

        // Кнопка Add To Cart
        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            int itemIndex = ItemsListBox.SelectedIndex;

            if (itemIndex == -1 || CurrentCustomer == null) return;

            CurrentCustomer.Cart.Items.Add(_items[itemIndex]);
            UpdateCartListBox();
        }

        // Кнопка Remove Item
        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            int cartIndex = CartListBox.SelectedIndex;

            if (cartIndex == -1 || CurrentCustomer == null) return;

            CurrentCustomer.Cart.Items.RemoveAt(cartIndex);
            UpdateCartListBox();
        }

        // Кнопка Clear Cart
        private void ClearCartButton_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer == null) return;

            CurrentCustomer.Cart.Items.Clear();
            UpdateCartListBox();
        }

        /// <summary>
        /// Обработчик нажатия кнопки создания заказа.
        /// </summary>
        private void CreateOrderButton_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer == null || CurrentCustomer.Cart.Items.Count == 0) return;

            Order newOrder;

            if (CurrentCustomer.IsPriority)
            {
                newOrder = new PriorityOrder(
                    CurrentCustomer.Address,
                    CurrentCustomer.Cart.Items,
                    DateTime.Now,
                    "9:00-11:00"
                );
            }
            else
            {
                newOrder = new Order(CurrentCustomer.Address, CurrentCustomer.Cart.Items);
            }

            CurrentCustomer.Orders.Add(newOrder);
            CurrentCustomer.Cart.Items.Clear();
            UpdateCartListBox();
        }
    }
}