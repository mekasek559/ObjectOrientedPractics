using ObjectOrientedPractics.Model;
using System;
using System.Windows.Forms;

namespace ObjectOrientedPractics
{
    /// <summary>
    /// √лавное окно приложени€.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// ’ранилище данных магазина (товары и покупатели).
        /// </summary>
        private Store _store = new Store();

        /// <summary>
        /// —оздает экземпл€р главного окна <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            // ѕередаем списки данных из Store во вкладки
            itemsTab1.Items = _store.Items;
            customersTab1.Customers = _store.Customers;
            cartsTab1.Items = _store.Items;
            cartsTab1.Customers = _store.Customers;
            ordersTab1.Customers = _store.Customers;

            // ѕодписываемс€ на событие изменени€ товаров на вкладке ItemsTab
            itemsTab1.ItemsChanged += ItemsTab1_ItemsChanged;
            customersTab1.CustomersChanged += CustomersTab1_CustomersChanged;
        }

        /// <summary>
        /// ќбработчик событи€ изменени€ товаров, обновл€ющий данные на остальных вкладках.
        /// </summary>
        private void ItemsTab1_ItemsChanged(object sender, EventArgs e)
        {
            cartsTab1.RefreshData();
            ordersTab1.RefreshData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// ќбработчик событи€ изменени€ покупателей, обновл€ющий данные на остальных вкладках.
        /// </summary>
        private void CustomersTab1_CustomersChanged(object sender, EventArgs e)
        {
            cartsTab1.RefreshData();
            ordersTab1.RefreshData();
        }
    }
}