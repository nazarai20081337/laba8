using System;
using System.Collections.Generic;

namespace FacultativeApp
{
    // Консольное приложение с интерактивным текстовым меню
    class Program
    {
        static List<Tutor> tutors = new List<Tutor>();
        static List<Course> courses = new List<Course>();
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // начальные тестовые данные
            Tutor t1 = new Tutor("Иванов", "Иван", "Иванович",
                "ПОИСиТ", "старший преподаватель");
            Tutor t2 = new Tutor("Петрова", "Анна", "Сергеевна",
                "ИС", "доцент");
            tutors.Add(t1);
            tutors.Add(t2);
            courses.Add(new Course("Основы алгоритмизации на C#", 36, t1));
            courses.Add(new Course("Проектирование БД", 24, t2));
            students.Add(new Student("Кононович", "Никита", "Алексеевич",
                "10501126", "1050112601"));

            int selectItem = 0;
            while (selectItem != 8)
            {
                Console.WriteLine();
                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 - Добавить преподавателя");
                Console.WriteLine("2 - Добавить курс");
                Console.WriteLine("3 - Зарегистрировать студента");
                Console.WriteLine("4 - Записать студента на курс");
                Console.WriteLine("5 - Выставить оценку и отзыв");
                Console.WriteLine("6 - Показать курсы и оценки");
                Console.WriteLine("7 - Список студентов");
                Console.WriteLine("8 - Выход");
                selectItem = ReadInt("> ", 1, 8);
                switch (selectItem)
                {
                    case 1: AddTutor(); break;
                    case 2: AddCourse(); break;
                    case 3: RegisterStudent(); break;
                    case 4: EnrollStudent(); break;
                    case 5: PutGradeToStudent(); break;
                    case 6: PrintCoursesAndGrades(); break;
                    case 7: PrintStudents(); break;
                }
            }
        }

        // ввод целого числа от min до max с повтором при ошибке
        static int ReadInt(string prompt, int min, int max)
        {
            int value = 0;
            bool correctInput = false;
            do
            {
                Console.Write(prompt);
                correctInput = int.TryParse(Console.ReadLine(),
                    out value) && value >= min && value <= max;
                if (!correctInput)
                {
                    Console.WriteLine("Ошибка ввода! Введите число от "
                        + min + " до " + max);
                }
            }
            while (!correctInput);
            return value;
        }

        // ввод непустой строки
        static string ReadText(string prompt)
        {
            string text = "";
            do
            {
                Console.Write(prompt);
                text = Console.ReadLine().Trim();
                if (text == "")
                {
                    Console.WriteLine("Ошибка ввода! Пустая строка");
                }
            }
            while (text == "");
            return text;
        }

        // поиск студента по номеру зачётной книжки
        static Student FindStudent(string recordBook)
        {
            foreach (Student s in students)
            {
                if (s.RecordBookNumber == recordBook)
                {
                    return s;
                }
            }
            return null;
        }

        // 1 – добавление преподавателя
        static void AddTutor()
        {
            string lastName = ReadText("Фамилия преподавателя: ");
            string firstName = ReadText("Имя преподавателя: ");
            string middleName = ReadText("Отчество преподавателя: ");
            string department = ReadText("Кафедра: ");
            string position = ReadText("Должность: ");
            Tutor tutor = new Tutor(lastName, firstName, middleName,
                department, position);
            tutors.Add(tutor);
            Console.WriteLine("Добавлен преподаватель: " + tutor.About());
        }

        // 2 – добавление курса с закреплением преподавателя
        static void AddCourse()
        {
            if (tutors.Count == 0)
            {
                Console.WriteLine("Сначала добавьте преподавателя");
                return;
            }
            string title = ReadText("Название курса: ");
            int hours = ReadInt("Количество часов: ", 1, 500);
            Console.WriteLine("Выберите преподавателя:");
            for (int i = 0; i < tutors.Count; i++)
            {
                Console.WriteLine((i + 1) + " | " + tutors[i].About());
            }
            int idx = ReadInt("Номер преподавателя: ", 1, tutors.Count);
            Course course = new Course(title, hours, tutors[idx - 1]);
            courses.Add(course);
            Console.WriteLine("Добавлен курс: " + course.Print());
        }

        // 3 – регистрация студента
        static void RegisterStudent()
        {
            string book = ReadText("Номер зачётной книжки: ");
            if (FindStudent(book) != null)
            {
                Console.WriteLine("Студент с таким номером уже есть");
                return;
            }
            string lastName = ReadText("Фамилия: ");
            string firstName = ReadText("Имя: ");
            string middleName = ReadText("Отчество: ");
            string group = ReadText("Номер группы: ");
            Student student = new Student(lastName, firstName,
                middleName, group, book);
            students.Add(student);
            Console.WriteLine("Зарегистрирован студент: " + student.Info());
        }

        // 4 – запись студента на один или несколько курсов
        static void EnrollStudent()
        {
            if (courses.Count == 0 || students.Count == 0)
            {
                Console.WriteLine("Нет курсов или студентов");
                return;
            }
            string book = ReadText("Номер зачётной книжки студента: ");
            Student student = FindStudent(book);
            if (student == null)
            {
                Console.WriteLine("Студент не найден");
                return;
            }
            Console.WriteLine("Доступные курсы:");
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine((i + 1) + " | " + courses[i].Title
                    + " (" + courses[i].Hours + " ч.) | Студентов: "
                    + courses[i].GetStudentCount());
            }
            int item = ReadInt("Номер курса (0 - конец записи): ",
                0, courses.Count);
            while (item != 0)
            {
                Course selected = courses[item - 1];
                if (student.EnrollToCourse(selected))
                {
                    Console.WriteLine("Студент записан на курс: "
                        + selected.Title);
                }
                else
                {
                    Console.WriteLine("Студент уже записан на этот курс");
                }
                item = ReadInt("Номер курса (0 - конец записи): ",
                    0, courses.Count);
            }
        }

        // 5 – выставление оценки и отзыва преподавателем
        static void PutGradeToStudent()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("Список курсов пуст");
                return;
            }
            Console.WriteLine("Курсы:");
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine((i + 1) + " | " + courses[i].Title
                    + " (" + courses[i].Hours + " ч.) | Студентов: "
                    + courses[i].GetStudentCount());
            }
            int idx = ReadInt("Номер курса: ", 1, courses.Count);
            Course course = courses[idx - 1];
            string book = ReadText("Номер зачётной книжки студента: ");
            Student student = FindStudent(book);
            if (student == null || !course.HasStudent(student))
            {
                Console.WriteLine("Студент не записан на данный курс");
                return;
            }
            int value = ReadInt("Оценка (" + Grade.MinValue + "–"
                + Grade.MaxValue + "): ", Grade.MinValue, Grade.MaxValue);
            string review = ReadText("Отзыв преподавателя: ");
            Grade grade = course.Tutor.PutGrade(student, course,
                value, review);
            Console.WriteLine("Выставлена оценка: " + grade.Print());
        }

        // 6 – вывод перечня курсов и оценок
        static void PrintCoursesAndGrades()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("Курсов нет");
                return;
            }
            Console.WriteLine("Курсы факультатива:");
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine((i + 1) + " | " + courses[i].Print());
                courses[i].PrintGrades();
            }
        }

        // 7 – вывод списка студентов
        static void PrintStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Студентов нет");
                return;
            }
            Console.WriteLine("Зарегистрированные студенты:");
            for (int i = 0; i < students.Count; i++)
            {
                Console.WriteLine((i + 1) + " | " + students[i].Info());
            }
        }
    }
}