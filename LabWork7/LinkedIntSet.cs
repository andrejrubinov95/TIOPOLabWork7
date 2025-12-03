using LabWork7;
using System;

namespace LabWork7
{
    /// <summary>
    /// Реализация множества целых чисел на основе отсортированного односвязного списка.
    ///
    /// Инварианты:
    /// 1) Список отсортирован по возрастанию.
    /// 2) В списке нет повторяющихся значений.
    /// 3) Count == количеству узлов в списке.
    /// 4) IsEmpty эквивалентно (Count == 0) и (head == null).
    /// </summary>
    public class LinkedIntSet : IIntSet
    {
        /// <summary>Внутренний узел односвязного списка.</summary>
        private sealed class Node
        {
            public int Value;
            public Node Next;

            public Node(int value, Node next)
            {
                Value = value;
                Next = next;
            }
        }

        private Node _head;
        private int _count;

        public int Count => _count;

        public bool IsEmpty => _count == 0;

        public bool Contains(int value)
        {
            Node current = _head;
            // список отсортирован, поэтому можно остановиться раньше
            while (current != null && current.Value < value)
                current = current.Next;

            return current != null && current.Value == value;
        }

        public bool Add(int value)
        {
            // пустое множество
            if (_head == null)
            {
                _head = new Node(value, null);
                _count = 1;
                return true;
            }

            // дубликат головы — ничего не меняем
            if (value == _head.Value)
                return false;

            // вставка перед головой
            if (value < _head.Value)
            {
                _head = new Node(value, _head);
                _count++;
                return true;
            }

            // поиск позиции для вставки после головы
            Node current = _head;
            while (current.Next != null && current.Next.Value < value)
                current = current.Next;

            // дубликат в середине/в конце
            if (current.Next != null && current.Next.Value == value)
                return false;

            // вставка нового узла
            current.Next = new Node(value, current.Next);
            _count++;
            return true;
        }

        public bool Remove(int value)
        {
            if (_head == null)
                return false;

            // удаление первого узла
            if (_head.Value == value)
            {
                _head = _head.Next;
                _count--;
                return true;
            }

            Node current = _head;
            while (current.Next != null && current.Next.Value < value)
                current = current.Next;

            if (current.Next != null && current.Next.Value == value)
            {
                // «перешагиваем» через удаляемый узел
                current.Next = current.Next.Next;
                _count--;
                return true;
            }

            // элемент не найден
            return false;
        }

        public void Clear()
        {
            _head = null;
            _count = 0;
        }

        public int[] ToArray()
        {
            var result = new int[_count];
            Node current = _head;
            int i = 0;

            while (current != null)
            {
                result[i++] = current.Value;
                current = current.Next;
            }

            return result;
        }
    }
}
