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
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}