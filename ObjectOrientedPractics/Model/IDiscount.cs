using System.Collections.Generic;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Интерфейс, описывающий общие методы для всех видов скидок.
    /// </summary>
    public interface IDiscount
    {
        /// <summary>
        /// Возвращает текстовую информацию о скидке.
        /// </summary>
        string Info { get; }

        /// <summary>
        /// Рассчитывает размер доступной скидки для переданного списка товаров.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер скидки.</returns>
        double Calculate(List<Item> items);

        /// <summary>
        /// Применяет скидку к списку товаров и возвращает её размер.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер примененной скидки.</returns>
        double Apply(List<Item> items);

        /// <summary>
        /// Обновляет накопления скидки после совершения покупки.
        /// </summary>
        /// <param name="items">Список купленных товаров.</param>
        void Update(List<Item> items);
    }
}