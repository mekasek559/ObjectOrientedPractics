using System;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Сервисный класс для валидации данных.
    /// </summary>
    public static class ValueValidator
    {
        /// <summary>
        /// Проверяет, не превышает ли длина строки максимально допустимое значение.
        /// </summary>
        /// <param name="value">Проверяемая строка.</param>
        /// <param name="maxLength">Максимально допустимое количество символов.</param>
        /// <param name="propertyName">Имя проверяемого свойства для формирования сообщения об ошибке.</param>
        /// <exception cref="ArgumentException">Выбрасывается, если длина строки превышает значение <paramref name="maxLength"/>.</exception>
        public static void AssertStringOnLength(string value, int maxLength, string propertyName)
        {
            if (value != null && value.Length > maxLength)
            {
                throw new ArgumentException($"{propertyName} must be less than {maxLength} chars");
            }
        }
    }
}