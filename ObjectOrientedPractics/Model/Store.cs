using System.Collections.Generic;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит данные всех товаров и покупателей магазина.
    /// </summary>
    public class Store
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
        /// Возвращает и задает список товаров.
        /// </summary>
        public List<Item> Items
        {
            get => _items;
            set => _items = value;
        }

        /// <summary>
        /// Возвращает и задает список покупателей.
        /// </summary>
        public List<Customer> Customers
        {
            get => _customers;
            set => _customers = value;
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Store"/> с пустыми списками товаров и покупателей.
        /// </summary>
        public Store()
        {
            Items = new List<Item>();
            Customers = new List<Customer>();
        }
    }
}