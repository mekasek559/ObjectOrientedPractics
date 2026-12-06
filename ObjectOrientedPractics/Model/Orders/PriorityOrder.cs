using System;
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model.Orders
{
    /// <summary>
    /// Представляет заказ приоритетного обслуживания с выбором даты и времени доставки.
    /// </summary>
    public class PriorityOrder : Order
    {
        /// <summary>
        /// Желаемая дата доставки.
        /// </summary>
        private DateTime _deliveryDate;

        /// <summary>
        /// Желаемый диапазон времени доставки.
        /// </summary>
        private string _deliveryTime;

        /// <summary>
        /// Возвращает и задает желаемую дату доставки.
        /// </summary>
        public DateTime DeliveryDate
        {
            get => _deliveryDate;
            set => _deliveryDate = value;
        }

        /// <summary>
        /// Возвращает и задает желаемый диапазон времени доставки.
        /// </summary>
        public string DeliveryTime
        {
            get => _deliveryTime;
            set => _deliveryTime = value;
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="PriorityOrder"/> по умолчанию.
        /// </summary>
        public PriorityOrder() : base()
        {
            DeliveryDate = DateTime.Now;
            DeliveryTime = "9:00-11:00";
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="PriorityOrder"/> с заданными параметрами.
        /// </summary>
        /// <param name="address">Адрес доставки.</param>
        /// <param name="items">Список товаров в заказе.</param>
        /// <param name="deliveryDate">Желаемая дата доставки.</param>
        /// <param name="deliveryTime">Желаемый диапазон времени доставки.</param>
        public PriorityOrder(Address address, List<Item> items, DateTime deliveryDate, string deliveryTime)
            : base(address, items)
        {
            DeliveryDate = deliveryDate;
            DeliveryTime = deliveryTime;
        }
    }
}