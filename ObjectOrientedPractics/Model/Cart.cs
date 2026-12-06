using System.Collections.Generic;
using System;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Представляет корзину товаров покупателя.
    /// </summary>
    public class Cart : ICloneable
    {
        /// <summary>
        /// Список товаров в корзине.
        /// </summary>
        private List<Item> _items;

        /// <summary>
        /// Возвращает и задает список товаров в корзине.
        /// </summary>
        public List<Item> Items
        {
            get => _items;
            set => _items = value;
        }

        /// <summary>
        /// Возвращает общую стоимость всех товаров в корзине.
        /// </summary>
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
        /// Создает экземпляр класса <see cref="Cart"/>.
        /// </summary>
        public Cart()
        {
            Items = new List<Item>();
        }

        /// <inheritdoc />
        public object Clone()
        {
            Cart clone = new Cart();
            if (Items != null)
            {
                clone.Items = new List<Item>(Items);
            }
            return clone;
        }
    }
}