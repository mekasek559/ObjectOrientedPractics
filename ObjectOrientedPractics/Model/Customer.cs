using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Представляет покупателя в системе.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Уникальный идентификатор покупателя.
        /// </summary>
        private readonly int _id;

        /// <summary>
        /// Полное имя покупателя (ФИО).
        /// </summary>
        private string _fullname;

        /// <summary>
        /// Адрес доставки покупателя.
        /// </summary>
        private Address _address;

        /// <summary>
        /// Корзина товаров покупателя.
        /// </summary>
        private Cart _cart;

        /// <summary>
        /// Список заказов покупателя.
        /// </summary>
        private List<Order> _orders;

        /// <summary>
        /// Флаг приоритетного обслуживания покупателя.
        /// </summary>
        private bool _isPriority;

        /// <summary>
        /// Возвращает уникальный идентификатор покупателя.
        /// </summary>
        public int Id => _id;

        /// <summary>
        /// Список доступных скидок покупателя.
        /// </summary>
        private List<IDiscount> _discounts;

        /// <summary>
        /// Возвращает и задает список скидок покупателя.
        /// </summary>
        public List<IDiscount> Discounts
        {
            get => _discounts;
            set => _discounts = value;
        }

        /// <summary>
        /// Возвращает и задает полное имя покупателя. Должно содержать не более 200 символов.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается, если длина строки превышает 200 символов.</exception>
        public string Fullname
        {
            get => _fullname;
            set
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(Fullname));
                _fullname = value;
            }
        }

        /// <summary>
        /// Возвращает и задает адрес доставки покупателя.
        /// </summary>
        public Address Address
        {
            get => _address;
            set => _address = value;
        }

        /// <summary>
        /// Возвращает и задает корзину товаров покупателя.
        /// </summary>
        public Cart Cart
        {
            get => _cart;
            set => _cart = value;
        }

        /// <summary>
        /// Возвращает и задает список заказов покупателя.
        /// </summary>
        public List<Order> Orders
        {
            get => _orders;
            set => _orders = value;
        }
        /// <summary>
        /// Возвращает и задает значение, указывающее, является ли покупатель приоритетным.
        /// </summary>
        public bool IsPriority
        {
            get => _isPriority;
            set => _isPriority = value;
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Customer"/> по умолчанию.
        /// </summary>
        public Customer()
        {
            _id = IdGenerator.GetNextId();
            Address = new Address();
            Cart = new Cart();
            Orders = new List<Order>();
            IsPriority = false;
            Discounts = new List<IDiscount> { new PointsDiscount() };
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Customer"/> с инициализацией полей.
        /// </summary>
        /// <param name="fullname">Полное имя покупателя. Должно быть не более 200 символов.</param>
        /// <param name="address">Объект адреса доставки.</param>
        public Customer(string fullname, Address address)
        {
            _id = IdGenerator.GetNextId();
            Fullname = fullname;
            Address = address;
            Cart = new Cart();
            Orders = new List<Order>();
            IsPriority = false;
            Discounts = new List<IDiscount> { new PointsDiscount() };
        }
    }
}