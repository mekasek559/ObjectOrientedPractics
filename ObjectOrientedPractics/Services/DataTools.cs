using System;
using System.Collections.Generic;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Сервисный класс для фильтрации и сортировки товаров с использованием делегатов.
    /// </summary>
    public static class DataTools
    {
        /// <summary>
        /// Фильтрует список товаров по заданному критерию (без использования LINQ).
        /// </summary>
        /// <param name="items">Исходный список товаров.</param>
        /// <param name="predicate">Делегат-критерий отбора товаров.</param>
        /// <returns>Новый список товаров, удовлетворяющих критерию.</returns>
        public static List<Item> Filter(List<Item> items, Func<Item, bool> predicate)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            var result = new List<Item>();
            foreach (var item in items)
            {
                if (predicate(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }

        /// <summary>
        /// Сортирует список товаров по правилу сравнения, переданному через делегат.
        /// </summary>
        /// <param name="items">Исходный список товаров.</param>
        /// <param name="compare">Делегат сравнения двух товаров.</param>
        /// <returns>Новый упорядоченный список товаров.</returns>
        public static List<Item> Sort(List<Item> items, Func<Item, Item, bool> compare)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            if (compare == null)
                throw new ArgumentNullException(nameof(compare));

            var sortedList = new List<Item>(items);

            for (int i = 0; i < sortedList.Count; i++)
            {
                for (int j = 1; j < sortedList.Count; j++)
                {
                    if (compare(sortedList[j], sortedList[j - 1]))
                    {
                        Item temp = sortedList[j];
                        sortedList[j] = sortedList[j - 1];
                        sortedList[j - 1] = temp;
                    }
                }
            }

            return sortedList;
        }

        #region Критерии фильтрации (пункты 3–6)

        /// <summary>
        /// Критерий фильтрации: стоимость товара выше 5000.
        /// </summary>
        public static bool FilterByCostAbove5000(Item item)
        {
            return item.Cost > 5000;
        }

        /// <summary>
        /// Критерий фильтрации: товар принадлежит первой категории в перечислении Category.
        /// </summary>
        public static bool FilterByFirstCategory(Item item)
        {
            return item.Category == (Category)0;
        }

        #endregion

        #region Критерии сортировки (пункт 12)

        /// <summary>
        /// Сравнение товаров по имени (по возрастанию).
        /// </summary>
        public static bool CompareByName(Item item1, Item item2)
        {
            return string.Compare(item1.Name, item2.Name, StringComparison.OrdinalIgnoreCase) < 0;
        }

        /// <summary>
        /// Сравнение товаров по возрастанию стоимости.
        /// </summary>
        public static bool CompareByCostAscending(Item item1, Item item2)
        {
            return item1.Cost < item2.Cost;
        }

        /// <summary>
        /// Сравнение товаров по убыванию стоимости.
        /// </summary>
        public static bool CompareByCostDescending(Item item1, Item item2)
        {
            return item1.Cost > item2.Cost;
        }

        #endregion
    }
}