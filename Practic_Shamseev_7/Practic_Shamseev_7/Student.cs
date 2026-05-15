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
}