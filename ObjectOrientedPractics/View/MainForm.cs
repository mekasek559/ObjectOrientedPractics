using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.View.Tabs;
using System;
using System.Windows.Forms;

namespace ObjectOrientedPractics
{
    /// <summary>
    /// Главное окно приложения.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Хранилище данных магазина (товары и покупатели).
        /// </summary>
        private Store _store = new Store();

        /// <summary>
        /// Создает экземпляр главного окна <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            // Передаем списки данных из Store во вкладки
            itemsTab1.Items = _store.Items;
            customersTab1.Customers = _store.Customers;
            cartsTab1.Items = _store.Items;
            cartsTab1.Customers = _store.Customers;
            ordersTab1.Customers = _store.Customers;

            // Подписываемся на событие переключения вкладок
            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
        }

        /// <summary>
        /// Обработчик переключения вкладок в главном окне.
        /// </summary>
        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 2)
            {
                cartsTab1.RefreshData();
            }
            else if (tabControl1.SelectedIndex == 3)
            {
                ordersTab1.RefreshData();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}