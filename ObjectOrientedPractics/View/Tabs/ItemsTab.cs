using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class ItemsTab : UserControl
    {
        // Список всех товаров
        private List<Item> _items = new List<Item>();

        // Текущий выбранный товар
        private Item _currentItem;

        /// <summary>
        /// Возвращает и задает список товаров вкладки.
        /// </summary>
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public List<Item> Items
        {
            get => _items;
            set
            {
                _items = value;
                ItemslistBox.Items.Clear();

                if (_items != null)
                {
                    foreach (var item in _items)
                    {
                        ItemslistBox.Items.Add(item.Name);
                    }
                }
            }
        }

        public ItemsTab()
        {
            InitializeComponent();

            IdTextBox.ReadOnly = true;

            // Заполняем ComboBox всеми категориями из перечисления
            CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));
            CategoryComboBox.SelectedIndex = -1;

            // Подписываемся на события
            AddButton.Click += AddButton_Click;
            RemoveButton.Click += RemoveButton_Click;
            ItemslistBox.SelectedIndexChanged += ItemslistBox_SelectedIndexChanged;

            CostTextBox.TextChanged += CostTextBox_TextChanged;
            NameTextBox.TextChanged += NameTextBox_TextChanged;
            DescriptionTextBox.TextChanged += DescriptionTextBox_TextChanged;

            // Событие выбора категории
            CategoryComboBox.SelectedIndexChanged += CategoryComboBox_SelectedIndexChanged;
        }

        // Кнопка Add
        private void AddButton_Click(object sender, EventArgs e)
        {
            // Передаем Category.Other 4-м параметром в конструктор
            _currentItem = new Item("Товар " + (_items.Count + 1), "Описание", 0, Category.Other);

            _items.Add(_currentItem);
            ItemslistBox.Items.Add(_currentItem.Name);
            ItemslistBox.SelectedIndex = _items.Count - 1;
        }

        // Кнопка Remove
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            int index = ItemslistBox.SelectedIndex;

            // Если ничего не выбрано — ничего не делаем
            if (index == -1) return;

            // Удаляем товар из обоих списков
            _items.RemoveAt(index);
            ItemslistBox.Items.RemoveAt(index);
            _currentItem = null;

            // Очищаем текстовые поля
            IdTextBox.Text = "";
            CostTextBox.Text = "";
            NameTextBox.Text = "";
            DescriptionTextBox.Text = "";
            CategoryComboBox.SelectedIndex = -1;
        }

        // Выбор товара в списке
        private void ItemslistBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Если выбор сбросился
            if (ItemslistBox.SelectedIndex == -1) return;

            // Запоминаем выбранный товар и выводим его данные в TextBox
            _currentItem = _items[ItemslistBox.SelectedIndex];

            IdTextBox.Text = _currentItem.Id.ToString();
            CostTextBox.Text = _currentItem.Cost.ToString();
            CategoryComboBox.SelectedItem = _currentItem.Category; // Отображаем категорию
            NameTextBox.Text = _currentItem.Name;
            DescriptionTextBox.Text = _currentItem.Info;
        }

        // Изменение стоимости
        private void CostTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentItem == null) return;

            try
            {
                _currentItem.Cost = double.Parse(CostTextBox.Text);
            }
            catch
            {

            }
        }

        // Изменение названия
        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentItem == null) return;

            try
            {
                _currentItem.Name = NameTextBox.Text;

                // Обновляем строчку в списке слева
                ItemslistBox.Items[ItemslistBox.SelectedIndex] = _currentItem.Name;
            }
            catch
            {

            }
        }

        // Изменение описания
        private void DescriptionTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentItem == null) return;

            try
            {
                _currentItem.Info = DescriptionTextBox.Text;
            }
            catch
            {

            }
        }
        // Изменение категории
        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentItem == null || CategoryComboBox.SelectedIndex == -1) return;

            _currentItem.Category = (Category)CategoryComboBox.SelectedItem;
        }
        private void ItemsTab_Load(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}