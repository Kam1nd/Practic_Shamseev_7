using System;

namespace UniversityContainer
{
    public class Student
    {
        public int Id { get; set; }               
        public string FullName { get; set; }      
        public string Group { get; set; }         
        public string Specialty { get; set; }     
        public double AverageGrade { get; set; }  

        public Student(int id, string fullName, string group, string specialty, double averageGrade)
        {
            Id = id;
            FullName = fullName;
            Group = group;
            Specialty = specialty;
            AverageGrade = averageGrade;
        }

        public override string ToString()
        {
            return $"№{Id} | {FullName} | Группа: {Group} | Специальность: {Specialty} | Ср.балл: {AverageGrade:F2}";
        }
    }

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
            {
                Resize(capacity * 2);
            }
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

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Практическая работа 7. Контейнер: Университет ===\n");

            var university = new DynamicContainer<Student>();
            Console.WriteLine($"[Инициализация] Ёмкость по умолчанию: {university.Capacity}, Элементов: {university.Count}");

            Console.WriteLine("\nДобавление 1000 студентов...");
            for (int i = 0; i < 1000; i++)
            {
                university.Add(new Student(
                    id: i + 1,
                    fullName: $"Иванов Иван {i + 1}-й",
                    group: $"ГР-{(i % 5) + 1}01",
                    specialty: i % 2 == 0 ? "Информатика" : "Прикладная математика",
                    averageGrade: 3.5 + (i % 4) * 0.35
                ));
            }
            Console.WriteLine($"Успешно добавлено: {university.Count} студентов. Текущая ёмкость: {university.Capacity}");
            Console.WriteLine("Контейнер автоматически расширялся при заполнении (4 → 8 → 16 → ... → 1024).");

            Console.WriteLine("\nПроверка доступа по индексам:");
            Console.WriteLine($"[0]   -> {university[0]}");
            Console.WriteLine($"[500] -> {university[500]}");
            Console.WriteLine($"[999] -> {university[999]}");

            Console.WriteLine("\nТестирование Insert и RemoveAt:");
            var newStudent = new Student(9999, "Петров Пётр", "ГР-99", "Физика", 4.8);
            university.Insert(10, newStudent);
            Console.WriteLine($"После Insert(10): индекс 10 содержит -> {university[10]}");

            university.RemoveAt(10);
            Console.WriteLine($"После RemoveAt(10): индекс 10 восстановлен -> {university[10]}");

            Console.WriteLine("\nПроверка границ и обработки исключений:");
            SafeAccessTest(university, 1000, "Доступ");
            SafeAccessTest(university, -1, "Доступ");
            SafeAccessTest(university, 1005, "Удаление");

            Console.WriteLine("\nРабота контейнера завершена успешно.");
        }

        static void SafeAccessTest(DynamicContainer<Student> container, int index, string operation)
        {
            Console.Write($"  Попытка {operation.ToLower()} по индексу {index,4}: ");
            try
            {
                if (operation == "Доступ") Console.WriteLine(container[index]);
                else if (operation == "Удаление") container.RemoveAt(index);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"{ex.Message}");
            }
        }
    }
}