using System;

namespace FacultativeApp
{
    // Оценка и отзыв преподавателя студенту по окончании курса
    public class Grade
    {
        public const int MinValue = 1;
        public const int MaxValue = 10;

        public Student Student { get; private set; }
        public Course Course { get; private set; }
        public int Value { get; private set; }
        public string Review { get; private set; }
        public DateTime Date { get; private set; }

        public Grade(Student student, Course course, int value,
            string review, DateTime date)
        {
            if (value < MinValue || value > MaxValue)
            {
                throw new ArgumentOutOfRangeException("value",
                    "Оценка должна быть в диапазоне от 1 до 10");
            }
            Student = student;
            Course = course;
            Value = value;
            Review = review;
            Date = date;
        }

        // оценка и отзыв в виде строки
        public string Print()
        {
            return Student.GetFIO() + " | " + Course.Title
                + " | Оценка: " + Value + " | "
                + Date.ToString("dd.MM.yyyy") + " | Отзыв: " + Review;
        }
    }
}