using System;
using System.Collections.Generic;

namespace FacultativeApp
{
    public class Course
    {
        public string Title { get; private set; }
        public int Hours { get; private set; }
        public Tutor Tutor { get; private set; }

        protected List<Student> Students;
        protected List<Grade> Grades;

        public Course(string title, int hours, Tutor tutor)
        {
            Title = title;
            Hours = hours;
            Tutor = tutor;
            Students = new List<Student>();
            Grades = new List<Grade>();
        }

        // добавление студента на курс (повторная запись не допускается)
        public bool AddStudent(Student student)
        {
            if (student != null && !Students.Contains(student))
            {
                Students.Add(student);
                return true;
            }
            return false;
        }

        // проверка, записан ли студент на данный курс
        public bool HasStudent(Student student)
        {
            return Students.Contains(student);
        }

        // добавление выставленной оценки в список оценок курса
        public void AddGrade(Grade grade)
        {
            if (grade == null)
            {
                throw new ArgumentNullException("grade");
            }
            if (!Students.Contains(grade.Student))
            {
                throw new InvalidOperationException(
                    "Студент не записан на данный курс");
            }
            Grades.Add(grade);
        }

        // количество записанных на курс студентов
        public int GetStudentCount()
        {
            return Students.Count;
        }

        // сведения о курсе в виде строки
        public string Print()
        {
            return Title + " (" + Hours + " ч.) | Преподаватель: "
                + Tutor.About() + " | Студентов: " + GetStudentCount();
        }

        // вывод списка оценок и отзывов по курсу
        public void PrintGrades()
        {
            if (Grades.Count > 0)
            {
                Console.WriteLine("   Оценки по курсу:");
                int index = 1;
                foreach (Grade grade in Grades)
                {
                    Console.WriteLine("   " + index + ". " + grade.Print());
                    index++;
                }
            }
            else
            {
                Console.WriteLine("   Оценки по курсу ещё не выставлены");
            }
        }
    }
}