namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Сервисный класс для генерации уникальных идентификаторов.
    /// </summary>
    public static class IdGenerator
    {
        /// <summary>
        /// Счетчик для формирования следующего идентификатора.
        /// </summary>
        private static int _id = 1;

        /// <summary>
        /// Генерирует и возвращает следующий уникальный идентификатор.
        /// </summary>
        /// <returns>Следующий уникальный целочисленный идентификатор.</returns>
        public static int GetNextId()
        {
            return _id++;
        }
    }
}