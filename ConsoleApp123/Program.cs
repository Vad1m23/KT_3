using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp03
{
    public class Student
    {
        private int studentId;
        protected string name;
        internal string faculty;
        protected internal double averageGrade;

        public Student(int id, string name, string faculty, double avgGrade)
        {
            studentId = id;
            this.name = name;
            this.faculty = faculty;
            averageGrade = avgGrade;
        }

        private void GenerateNewId()
        {
            Random rnd = new Random();
            studentId = rnd.Next(1000, 9999);
        }

        protected void ShowProtectedInfo()
        {
            Console.WriteLine($"Защищенный метод: Студент {name} учится на {faculty}.");
        }

        internal void ShowInternalInfo()
        {
            Console.WriteLine($"Внутренний метод: Средний балл студента = {averageGrade}");
        }

        protected internal void ShowProtectedInternalInfo()
        {
            Console.WriteLine($"Protected Internal метод: ID студента = {studentId}");
        }

        public string GetName()
        {
            return name;
        }
    }

    public class AdvancedStudent : Student
    {
        public AdvancedStudent(int id, string name, string faculty, double avgGrade)
            : base(id, name, faculty, avgGrade)
        {
        }

        public void UseProtectedMethod()
        {
            ShowProtectedInfo();
        }

        public void UseProtectedInternalMethod()
        {
            ShowProtectedInternalInfo();
        }
    }

    public class StudentManager
    {
        public void ManageStudent(Student student)
        {
            student.ShowInternalInfo();
            student.ShowProtectedInternalInfo();
            student.faculty = "Информатика";
            Console.WriteLine($"Менеджер изменил факультет на: {student.faculty}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Тест 1: Базовый студент");
            Student student = new Student(1, "Иван", "Математика", 4.5);
            Console.WriteLine("Имя студента: " + student.GetName());
            Console.WriteLine("\nТест 2: Продвинутый студент (наследник)");
            AdvancedStudent advStudent = new AdvancedStudent(2, "Мария", "Физика", 5.0);
            advStudent.UseProtectedMethod();
            advStudent.UseProtectedInternalMethod();
            Console.WriteLine("\nТест 3: StudentManager (внутри сборки)");
            StudentManager manager = new StudentManager();
            manager.ManageStudent(student);
            Console.WriteLine("\nТест 4: Проверка ограничений");
            Console.WriteLine("Доступ к приватным и защищенным членам извне класса заблокирован компилятором.");
            Console.ReadLine();
        }
    }
}
