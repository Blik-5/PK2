using System;
using System.Collections.Generic;

namespace PK2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            YoungMan youngMan = new YoungMan("Сидорова Светлана", 20);
            Student student = new Student("Прохоров Дмитрий", 19, "1МОК", 2);
            Worker worker = new Worker("Чижиков Андрей", 27, "OOO РаботаСтрой");


            youngMan.ShowYoungManInfo();
            Console.WriteLine();

            student.ShowStudentInfo();
            Console.WriteLine();

            worker.ShowWorkerInfo();
            Console.WriteLine();

            Console.ReadKey();
        }
    }
    class YoungMan
    {
        // Свойства
        public string Name { get; set; }
        public int Age { get; set; }
        // Конструктор
        public YoungMan(string name, int age)
        {
            Name = name;
            Age = age;
        }
        // Метод показать
        public void ShowYoungManInfo()
        {
            Console.WriteLine("Данные человека: ");
            Console.WriteLine($"Имя: {Name}");
            Console.WriteLine($"Возвраст: {Age}");
            Console.WriteLine();
        }
    }

    class Student : YoungMan
    {
        // Свойства
        public string Colledge { get; set; }
        public int Course { get; set; }
        // Конструктор
        public Student(string name, int age, string colledge, int сourse) : base(name, age)
        {
            Colledge = colledge;
            Course = сourse;
        }
        // Метод
        public void ShowStudentInfo()
        {
            Console.WriteLine("Данные студента: ");
            Console.WriteLine($"Имя: {Name}");
            Console.WriteLine($"Возвраст: {Age}");
            Console.WriteLine($"Колледж: {Colledge}");
            Console.WriteLine($"Курс: {Course}");
            Console.WriteLine();
        }
    }

    class Worker : YoungMan
    {
        // Дополнительное св-во
        public string PlaceWork { get; set; }
        // Конструктор
        public Worker(string name, int age, string placeWork) : base(name, age)
        {
            PlaceWork = placeWork;
        }

        // Метод
        public void ShowWorkerInfo()
        {
            Console.WriteLine("Данные работника: ");
            Console.WriteLine($"Имя: {Name}");
            Console.WriteLine($"Возвраст: {Age}");
            Console.WriteLine($"Место работы: {PlaceWork}");
            Console.WriteLine();
        }
    }
}
