using System;

namespace UniversityContainer
{
    public class DynamicContainer<T>
    {
        private T[] data;
        private int size;
        private int capacity;

        public DynamicContainer(int initialCapacity = 4)
        {
            if (initialCapacity < 0) throw new ArgumentException("Начальная ёмкость не может быть отрицательной.");
            capacity = initialCapacity;
            data = new T[capacity];
            size = 0;
        }

        public int Count => size;
        public int Capacity => capacity;

        public void Add(T item)
        {
            if (size == capacity)
                Resize(capacity * 2);
            data[size++] = item;
        }

        public T this[int index]
        {
            get
            {
                CheckIndex(index, isInsert: false);
                return data[index];
            }
            set
            {
                CheckIndex(index, isInsert: false);
                data[index] = value;
            }
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс выходит за допустимый диапазон для вставки.");

            if (size == capacity)
                Resize(capacity * 2);

            for (int i = size; i > index; i--)
                data[i] = data[i - 1];

            data[index] = item;
            size++;
        }

        public void RemoveAt(int index)
        {
            CheckIndex(index, isInsert: false);

            for (int i = index; i < size - 1; i++)
                data[i] = data[i + 1];

            data[size - 1] = default;
            size--;
        }

        private void Resize(int newCapacity)
        {
            T[] newData = new T[newCapacity];
            Array.Copy(data, newData, size);
            data = newData;
            capacity = newCapacity;
        }

        private void CheckIndex(int index, bool isInsert)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс выходит за допустимый диапазон.");
        }
    }
}