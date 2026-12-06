using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model.Orders
{
    /// <summary>
    /// Представляет заказ покупателя.
    /// </summary>
    public class Order : IEquatable<Order>
    {
        /// <summary>
        /// Уникальный идентификатор заказа.
        /// </summary>
        private readonly int _id;

        /// <summary>
        /// Дата и время создания заказа.
        /// </summary>
        private readonly DateTime _date;

        /// <summary>
        /// Адрес доставки заказа.
        /// </summary>
        private Address _address;

        /// <summary>
        /// Список товаров в заказе.
        /// </summary>
        private List<Item> _items;

        /// <summary>
        /// Статус выполнения заказа.
        /// </summary>
        private OrderStatus _status;

        /// <summary>
        /// Возвращает уникальный идентификатор заказа.
        /// </summary>
        public int Id => _id;

        /// <summary>
        /// Возвращает дату и время создания заказа.
        /// </summary>
        public DateTime Date => _date;

        /// <summary>
        /// Возвращает и задает адрес доставки заказа.
        /// </summary>
        public Address Address
        {
            get => _address;
            set => _address = value;
        }

        /// <summary>
        /// Возвращает и задает список товаров в заказе.
        /// </summary>
        public List<Item> Items
        {
            get => _items;
            set => _items = value;
        }

        /// <summary>
        /// Возвращает и задает статус заказа.
        /// </summary>
        public OrderStatus Status
        {
            get => _status;
            set => _status = value;
        }

        /// <summary>
        /// Возвращает общую стоимость всех товаров в заказе.
        /// </summary>

        /// <summary>
        /// Возвращает и задает размер примененной скидки.
        /// </summary>
        public double DiscountAmount { get; set; }

        /// <summary>
        /// Возвращает итоговую стоимость заказа с учетом скидки.
        /// </summary>
        public double Total => Amount - DiscountAmount;

        public double Amount
        {
            get
            {
                if (_items == null || _items.Count == 0)
                {
                    return 0.0;
                }

                double sum = 0.0;
                for (int i = 0; i < _items.Count; i++)
                {
                    sum += _items[i].Cost;
                }

                return sum;
            }
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Order"/> по умолчанию.
        /// </summary>
        public Order()
        {
            _id = IdGenerator.GetNextId();
            _date = DateTime.Now;
            Address = new Address();
            Items = new List<Item>();
            Status = OrderStatus.New;
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Order"/> с заданными параметрами.
        /// </summary>
        /// <param name="address">Адрес доставки.</param>
        /// <param name="items">Список товаров из корзины.</param>
        public Order(Address address, List<Item> items)
        {
            _id = IdGenerator.GetNextId();
            _date = DateTime.Now;
            Address = address;
            Items = new List<Item>(items);
            Status = OrderStatus.New;
        }

        /// <inheritdoc />
        public bool Equals(Order other)
        {
            if (other == null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            if (Id != other.Id
                || Date != other.Date
                || Status != other.Status
                || DiscountAmount != other.DiscountAmount
                || !Equals(Address, other.Address))
            {
                return false;
            }

            if (Items == null && other.Items == null)
            {
                return true;
            }

            if (Items == null || other.Items == null || Items.Count != other.Items.Count)
            {
                return false;
            }

            for (int i = 0; i < Items.Count; i++)
            {
                if (!Equals(Items[i], other.Items[i]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <inheritdoc />
        public override bool Equals(object other)
        {
            if (other == null)
            {
                return false;
            }

            if (other is not Order order)
            {
                return false;
            }

            return Equals(order);
        }
    }
}