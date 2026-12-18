using System;

namespace FacultativeApp
{
    // Студент, записывающийся на факультативные курсы
    public class Student : Person
    {
        public string GroupNumber { get; private set; }
        public string RecordBookNumber { get; private set; }

        public Student(string lastName, string firstName, string middleName,
            string groupNumber, string recordBookNumber)
            : base(lastName, firstName, middleName)
        {
            GroupNumber = groupNumber;
            RecordBookNumber = recordBookNumber;
        }

        // ФИО, номер группы и номер зачётной книжки студента
        public string Info()
        {
            return GetFIO() + ", гр. " + GroupNumber
                + ", зачётная книжка № " + RecordBookNumber;
        }

        // запись студента на выбранный курс
        public bool EnrollToCourse(Course course)
        {
            if (course == null)
            {
                return false;
            }
            return course.AddStudent(this);
        }
    }
}