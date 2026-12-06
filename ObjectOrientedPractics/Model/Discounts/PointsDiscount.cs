using System;
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model.Discounts
{
    /// <summary>
    /// Представляет накопительную скидку в баллах.
    /// </summary>
    public class PointsDiscount : IDiscount, IComparable<PointsDiscount>
    {
        /// <summary>
        /// Количество накопленных баллов.
        /// </summary>
        private int _points;

        /// <summary>
        /// Возвращает количество накопленных баллов.
        /// </summary>
        public int Points
        {
            get => _points;
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Количество баллов не может быть отрицательным.");
                }
                _points = value;
            }
        }

        /// <summary>
        /// Возвращает текстовую информацию о накопительной скидке.
        /// </summary>
        public string Info => $"Накопительная – {Points} баллов";

        /// <summary>
        /// Создает экземпляр класса <see cref="PointsDiscount"/> с нулевым балансом баллов.
        /// </summary>
        public PointsDiscount()
        {
            Points = 0;
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="PointsDiscount"/> с заданным количеством баллов.
        /// </summary>
        /// <param name="points">Начальное количество баллов.</param>
        public PointsDiscount(int points)
        {
            Points = points;
        }

        /// <summary>
        /// Рассчитывает размер доступной скидки (не более 30% от суммы товаров).
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер возможной скидки.</returns>
        public double Calculate(List<Item> items)
        {
            if (items == null || items.Count == 0)
            {
                return 0.0;
            }

            double amount = GetItemsAmount(items);
            int maxDiscount = (int)Math.Floor(amount * 0.3);

            return Points > maxDiscount ? maxDiscount : Points;
        }

        /// <summary>
        /// Применяет скидку к товарам и списывает использованные баллы.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер примененной скидки.</returns>
        public double Apply(List<Item> items)
        {
            double discount = Calculate(items);
            Points -= (int)discount;
            return discount;
        }

        /// <summary>
        /// Начисляет баллы в размере 10% от суммы покупки (с округлением в большую сторону).
        /// </summary>
        /// <param name="items">Список купленных товаров.</param>
        public void Update(List<Item> items)
        {
            if (items == null || items.Count == 0)
            {
                return;
            }

            double amount = GetItemsAmount(items);
            Points += (int)Math.Ceiling(amount * 0.1);
        }

        /// <summary>
        /// Подсчитывает общую стоимость списка товаров.
        /// </summary>
        private double GetItemsAmount(List<Item> items)
        {
            double sum = 0.0;
            for (int i = 0; i < items.Count; i++)
            {
                sum += items[i].Cost;
            }
            return sum;
        }

        /// <inheritdoc />
        public int CompareTo(PointsDiscount other)
        {
            if (other == null)
            {
                return 1;
            }

            return Points.CompareTo(other.Points);
        }
    }
}