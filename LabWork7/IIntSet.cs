namespace LabWork7
{
    /// <summary>
    /// АСД «множество целых чисел».
    /// Логическая структура — математическое множество (нет повторов).
    /// </summary>
    public interface IIntSet
    {
        /// <summary>Количество элементов множества.</summary>
        int Count { get; }

        /// <summary>Истина, если множество пусто.</summary>
        bool IsEmpty { get; }

        /// <summary>Проверка вхождения элемента в множество.</summary>
        bool Contains(int value);

        /// <summary>
        /// Добавление элемента.
        /// Возвращает true, если элемент действительно был добавлен,
        /// false — если такой элемент уже есть.
        /// </summary>
        bool Add(int value);

        /// <summary>
        /// Удаление элемента.
        /// Возвращает true, если элемент был найден и удалён.
        /// </summary>
        bool Remove(int value);

        /// <summary>Очистить множество.</summary>
        void Clear();

        /// <summary>Получить элементы множества в виде отсортированного массива.</summary>
        int[] ToArray();
    }
}
