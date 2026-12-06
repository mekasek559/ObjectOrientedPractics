using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;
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
        /// Флаг программного обновления списка скидок для предотвращения лишних пересчетов.
        /// </summary>
        private bool _isUpdatingDiscounts;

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
            DiscountsCheckedListBox.ItemCheck += DiscountsCheckedListBox_ItemCheck;
        }

        /// <summary>
        /// Обновляет списки товаров, покупателей, скидок и корзину на вкладке.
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
            UpdateDiscountsCheckedListBox();
            UpdateCartListBox();
        }

        /// <summary>
        /// Обновляет список скидок выбранного покупателя и включает все галочки по умолчанию.
        /// </summary>
        private void UpdateDiscountsCheckedListBox()
        {
            _isUpdatingDiscounts = true;
            DiscountsCheckedListBox.Items.Clear();

            if (CurrentCustomer != null)
            {
                foreach (var discount in CurrentCustomer.Discounts)
                {
                    DiscountsCheckedListBox.Items.Add(discount.Info, true);
                }
            }

            _isUpdatingDiscounts = false;
            UpdateAmountAndDiscount();
        }

        /// <summary>
        /// Обновляет список товаров в корзине и пересчитывает суммы.
        /// </summary>
        private void UpdateCartListBox()
        {
            CartListBox.Items.Clear();

            if (CurrentCustomer != null)
            {
                foreach (var item in CurrentCustomer.Cart.Items)
                {
                    CartListBox.Items.Add(item.Name);
                }
            }

            UpdateAmountAndDiscount();
        }

        /// <summary>
        /// Пересчитывает стоимость корзины, размер выбранных скидок и итоговую сумму.
        /// </summary>
        /// <param name="changedIndex">Индекс изменяемого флажка скидки, если вызов идет из ItemCheck.</param>
        /// <param name="newState">Новое состояние изменяемого флажка.</param>
        private void UpdateAmountAndDiscount(int changedIndex = -1, CheckState newState = CheckState.Unchecked)
        {
            if (CurrentCustomer == null)
            {
                AmountDigitLabel.Text = "0,00";
                DiscountAmountDigitLabel.Text = "0,00";
                TotalDigitLabel.Text = "0,00";
                return;
            }

            double amount = CurrentCustomer.Cart.Amount;
            double discountAmount = 0.0;

            for (int i = 0; i < CurrentCustomer.Discounts.Count; i++)
            {
                bool isChecked = (i == changedIndex)
                    ? (newState == CheckState.Checked)
                    : (i < DiscountsCheckedListBox.Items.Count && DiscountsCheckedListBox.GetItemChecked(i));

                if (isChecked)
                {
                    discountAmount += CurrentCustomer.Discounts[i].Calculate(CurrentCustomer.Cart.Items);
                }
            }

            double total = amount - discountAmount;

            AmountDigitLabel.Text = amount.ToString("F2");
            DiscountAmountDigitLabel.Text = discountAmount.ToString("F2");
            TotalDigitLabel.Text = total.ToString("F2");
        }

        /// <summary>
        /// Обработчик переключения галочки скидки в списке.
        /// </summary>
        private void DiscountsCheckedListBox_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_isUpdatingDiscounts) return;

            UpdateAmountAndDiscount(e.Index, e.NewValue);
        }

        /// <summary>
        /// Обработчик выбора покупателя в выпадающем списке.
        /// </summary>
        private void CustomerComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = CustomerComboBox.SelectedIndex;
            CurrentCustomer = index == -1 ? null : _customers[index];

            UpdateDiscountsCheckedListBox();
            UpdateCartListBox();
        }

        /// <summary>
        /// Обработчик нажатия кнопки добавления товара в корзину.
        /// </summary>
        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            int itemIndex = ItemsListBox.SelectedIndex;
            if (itemIndex == -1 || CurrentCustomer == null) return;

            CurrentCustomer.Cart.Items.Add(_items[itemIndex]);
            UpdateCartListBox();
        }

        /// <summary>
        /// Обработчик нажатия кнопки удаления товара из корзины.
        /// </summary>
        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            int cartIndex = CartListBox.SelectedIndex;
            if (cartIndex == -1 || CurrentCustomer == null) return;

            CurrentCustomer.Cart.Items.RemoveAt(cartIndex);
            UpdateCartListBox();
        }

        /// <summary>
        /// Обработчик нажатия кнопки очистки корзины.
        /// </summary>
        private void ClearCartButton_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer == null) return;

            CurrentCustomer.Cart.Items.Clear();
            UpdateCartListBox();
        }

        /// <summary>
        /// Обработчик нажатия кнопки оформления заказа с применением и обновлением скидок.
        /// </summary>
        private void CreateOrderButton_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer == null || CurrentCustomer.Cart.Items.Count == 0) return;

            // 1. Применяем только отмеченные галочкой скидки
            double discountAmount = 0.0;
            for (int i = 0; i < CurrentCustomer.Discounts.Count; i++)
            {
                if (DiscountsCheckedListBox.GetItemChecked(i))
                {
                    discountAmount += CurrentCustomer.Discounts[i].Apply(CurrentCustomer.Cart.Items);
                }
            }

            // 2. Обновляем накопления (баллы и проценты) для всех скидок покупателя
            foreach (var discount in CurrentCustomer.Discounts)
            {
                discount.Update(CurrentCustomer.Cart.Items);
            }

            // 3. Создаем заказ нужного типа и записываем примененную скидку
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

            newOrder.DiscountAmount = discountAmount;
            CurrentCustomer.Orders.Add(newOrder);

            // 4. Очищаем корзину и обновляем текст скидок с новыми баллами/процентами
            CurrentCustomer.Cart.Items.Clear();
            UpdateDiscountsCheckedListBox();
            UpdateCartListBox();
        }
    }
}