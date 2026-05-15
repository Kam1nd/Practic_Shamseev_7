using System;

namespace UniversityContainer
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Практическая работа 7. Контейнер: Университет ===\n");

            var university = new DynamicContainer<Student>();
            Console.WriteLine($"[Инициализация] Ёмкость: {university.Capacity}, Элементов: {university.Count}");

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