using System;

namespace FacultativeApp
{
    // Преподаватель, ведущий факультативный курс
    public class Tutor : Person
    {
        public string Department { get; private set; }
        public string Position { get; private set; }

        public Tutor(string lastName, string firstName, string middleName,
            string department, string position)
            : base(lastName, firstName, middleName)
        {
            Department = department;
            Position = position;
        }

        // ФИО преподавателя, должность и кафедра
        public string About()
        {
            return GetFIO() + ", " + Position + " (каф. " + Department + ")";
        }

        // выставление оценки студенту по курсу с добавлением отзыва
        public Grade PutGrade(Student student, Course course,
            int value, string review)
        {
            if (course == null || student == null)
            {
                throw new ArgumentNullException("Студент и курс обязательны");
            }
            if (course.Tutor != this)
            {
                throw new InvalidOperationException(
                    "Преподаватель не закреплён за этим курсом");
            }
            Grade grade = new Grade(student, course, value, review,
                DateTime.Now);
            course.AddGrade(grade);
            return grade;
        }
    }
}