using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class ItemsTab : UserControl
    {
        // Список всех товаров
        private List<Item> _items = new List<Item>();

        // Список отображаемых в ListBox товаров с учётом поиска и сортировки
        private List<Item> _displayedItems = new List<Item>();

        // Текущий выбранный товар
        private Item _currentItem;

        // Флаг для предотвращения зацикливания событий при программном обновлении UI
        private bool _isUpdatingUi;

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
                _items = value ?? new List<Item>();
                UpdateDisplayedItems();
            }
        }

        public ItemsTab()
        {
            InitializeComponent();

            IdTextBox.ReadOnly = true;

            // Заполняем ComboBox всеми категориями из перечисления
            CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));
            CategoryComboBox.SelectedIndex = -1;

            // Заполняем способы сортировки (пункты 14-15)
            OrderByComboBox.Items.AddRange(new object[]
            {
                "Name",
                "Cost (Ascending)",
                "Cost (Descending)"
            });
            OrderByComboBox.SelectedIndex = 0; // По умолчанию — сортировка по имени

            // Подписываемся на события
            AddButton.Click += AddButton_Click;
            RemoveButton.Click += RemoveButton_Click;
            ItemslistBox.SelectedIndexChanged += ItemslistBox_SelectedIndexChanged;

            FindTextBox.TextChanged += FindTextBox_TextChanged;
            OrderByComboBox.SelectedIndexChanged += OrderByComboBox_SelectedIndexChanged;

            CostTextBox.TextChanged += CostTextBox_TextChanged;
            NameTextBox.TextChanged += NameTextBox_TextChanged;
            DescriptionTextBox.TextChanged += DescriptionTextBox_TextChanged;
            CategoryComboBox.SelectedIndexChanged += CategoryComboBox_SelectedIndexChanged;
        }

        /// <summary>
        /// Фильтрует и сортирует товары, обновляя _displayedItems и ItemslistBox (пункты 9, 10, 15, 16).
        /// </summary>
        private void UpdateDisplayedItems()
        {
            if (_items == null) return;

            _isUpdatingUi = true;
            try
            {
                // Запоминаем текущий выбранный товар (пункт 15)
                Item selectedItem = _currentItem;

                // 1. Фильтрация по строке поиска (пункт 9)
                string searchText = FindTextBox.Text.Trim();
                List<Item> result;

                if (string.IsNullOrEmpty(searchText))
                {
                    result = new List<Item>(_items);
                }
                else
                {
                    result = DataTools.Filter(_items, item =>
                        item.Name != null &&
                        item.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0);
                }

                // 2. Сортировка отфильтрованного списка (пункты 12, 15, 16)
                switch (OrderByComboBox.SelectedIndex)
                {
                    case 0:
                        result = DataTools.Sort(result, DataTools.CompareByName);
                        break;
                    case 1:
                        result = DataTools.Sort(result, DataTools.CompareByCostAscending);
                        break;
                    case 2:
                        result = DataTools.Sort(result, DataTools.CompareByCostDescending);
                        break;
                }

                // 3. Обновляем отображаемый список и ListBox
                _displayedItems = result;
                ItemslistBox.Items.Clear();

                foreach (var item in _displayedItems)
                {
                    ItemslistBox.Items.Add(item.Name);
                }

                // 4. Восстанавливаем выделение на правой панели, если товар остался в списке (пункт 15)
                if (selectedItem != null)
                {
                    int newIndex = _displayedItems.IndexOf(selectedItem);
                    if (newIndex >= 0)
                    {
                        ItemslistBox.SelectedIndex = newIndex;
                        _currentItem = selectedItem;
                    }
                    else
                    {
                        ClearSelectedItemFields();
                    }
                }
                else
                {
                    ClearSelectedItemFields();
                }
            }
            finally
            {
                _isUpdatingUi = false;
            }
        }

        /// <summary>
        /// Очищает поля выбранного товара на правой панели.
        /// </summary>
        private void ClearSelectedItemFields()
        {
            _currentItem = null;
            IdTextBox.Text = "";
            CostTextBox.Text = "";
            NameTextBox.Text = "";
            DescriptionTextBox.Text = "";
            CategoryComboBox.SelectedIndex = -1;
        }

        // Поиск товара по подстроке
        private void FindTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateDisplayedItems();
        }

        // Изменение способа сортировки
        private void OrderByComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDisplayedItems();
        }

        // Кнопка Add
        private void AddButton_Click(object sender, EventArgs e)
        {
            var newItem = new Item("Товар " + (_items.Count + 1), "Описание", 0, Category.Other);
            _items.Add(newItem);
            _currentItem = newItem;

            UpdateDisplayedItems();
        }

        // Кнопка Remove
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            int index = ItemslistBox.SelectedIndex;
            if (index == -1) return;

            // Находим реальный индекс удаляемого товара в общем списке _items (пункт 10)
            Item itemToRemove = _displayedItems[index];
            int indexInAllItems = _items.IndexOf(itemToRemove);

            if (indexInAllItems >= 0)
            {
                _items.RemoveAt(indexInAllItems);
            }

            _currentItem = null;
            UpdateDisplayedItems();
        }

        // Выбор товара в списке
        private void ItemslistBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUi) return;

            if (ItemslistBox.SelectedIndex == -1)
            {
                ClearSelectedItemFields();
                return;
            }

            // Берём товар из _displayedItems, а не из _items (пункт 10)
            _currentItem = _displayedItems[ItemslistBox.SelectedIndex];

            _isUpdatingUi = true;
            try
            {
                IdTextBox.Text = _currentItem.Id.ToString();
                CostTextBox.Text = _currentItem.Cost.ToString();
                CategoryComboBox.SelectedItem = _currentItem.Category;
                NameTextBox.Text = _currentItem.Name;
                DescriptionTextBox.Text = _currentItem.Info;
            }
            finally
            {
                _isUpdatingUi = false;
            }
        }

        // Изменение стоимости
        private void CostTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUi || _currentItem == null) return;

            try
            {
                _currentItem.Cost = double.Parse(CostTextBox.Text);

                // Если активна сортировка по цене — обновляем порядок в списке
                if (OrderByComboBox.SelectedIndex == 1 || OrderByComboBox.SelectedIndex == 2)
                {
                    UpdateDisplayedItems();
                }
            }
            catch
            {

            }
        }

        // Изменение названия
        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUi || _currentItem == null) return;

            try
            {
                _currentItem.Name = NameTextBox.Text;
                UpdateDisplayedItems();
            }
            catch
            {

            }
        }

        // Изменение описания
        private void DescriptionTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUi || _currentItem == null) return;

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
            if (_isUpdatingUi || _currentItem == null || CategoryComboBox.SelectedIndex == -1) return;

            _currentItem.Category = (Category)CategoryComboBox.SelectedItem;
        }

        private void ItemsTab_Load(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
    }
}