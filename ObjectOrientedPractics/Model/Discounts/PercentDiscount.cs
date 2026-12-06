using ObjectOrientedPractics.Model.Enums;
using System;
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model.Discounts
{
    /// <summary>
    /// Представляет процентную скидку на конкретную категорию товаров.
    /// </summary>
    public class PercentDiscount : IDiscount, IComparable<PercentDiscount>
    {
        /// <summary>
        /// Текущий размер скидки в процентах (от 1 до 10).
        /// </summary>
        private int _percent;

        /// <summary>
        /// Общая сумма покупок товаров данной категории.
        /// </summary>
        private double _totalSpent;

        /// <summary>
        /// Возвращает категорию товаров, на которую действует скидка.
        /// </summary>
        public Category Category { get; private set; }

        /// <summary>
        /// Возвращает текущий размер скидки в процентах.
        /// </summary>
        public int Percent
        {
            get => _percent;
            private set
            {
                if (value < 1 || value > 10)
                {
                    throw new ArgumentException("Процент скидки должен быть в диапазоне от 1 до 10.");
                }
                _percent = value;
            }
        }

        /// <summary>
        /// Возвращает общую сумму покупок товаров данной категории.
        /// </summary>
        public double TotalSpent
        {
            get => _totalSpent;
            private set => _totalSpent = value;
        }

        /// <summary>
        /// Возвращает текстовую информацию о процентной скидке.
        /// </summary>
        public string Info => $"Процентная «{Category}» - {Percent}%";

        /// <summary>
        /// Создает экземпляр класса <see cref="PercentDiscount"/> для указанной категории.
        /// </summary>
        /// <param name="category">Категория товаров.</param>
        public PercentDiscount(Category category)
        {
            Category = category;
            Percent = 1;
            TotalSpent = 0.0;
        }

        /// <summary>
        /// Рассчитывает размер скидки для товаров соответствующей категории.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер скидки.</returns>
        public double Calculate(List<Item> items)
        {
            if (items == null || items.Count == 0)
            {
                return 0.0;
            }

            double categoryAmount = GetCategoryItemsAmount(items);
            return categoryAmount * (Percent / 100.0);
        }

        /// <summary>
        /// Применяет процентную скидку к списку товаров.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер примененной скидки.</returns>
        public double Apply(List<Item> items)
        {
            return Calculate(items);
        }

        /// <summary>
        /// Увеличивает сумму покупок категории и пересчитывает процент скидки (+1% за каждые 1000 руб., до 10%).
        /// </summary>
        /// <param name="items">Список купленных товаров.</param>
        public void Update(List<Item> items)
        {
            if (items == null || items.Count == 0)
            {
                return;
            }

            TotalSpent += GetCategoryItemsAmount(items);
            int calculatedPercent = 1 + (int)(TotalSpent / 1000.0);
            Percent = Math.Min(10, calculatedPercent);
        }

        /// <summary>
        /// Подсчитывает стоимость товаров нужной категории.
        /// </summary>
        private double GetCategoryItemsAmount(List<Item> items)
        {
            double sum = 0.0;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Category == Category)
                {
                    sum += items[i].Cost;
                }
            }
            return sum;
        }

        /// <inheritdoc />
        public int CompareTo(PercentDiscount other)
        {
            if (other == null)
            {
                return 1;
            }

            return Percent.CompareTo(other.Percent);
        }
    }
}