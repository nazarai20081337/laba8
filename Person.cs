using System;

namespace FacultativeApp
{
    // Человек – базовый класс для преподавателя и студента
    public class Person
    {
        public string LastName { get; protected set; }
        public string FirstName { get; protected set; }
        public string MiddleName { get; protected set; }

        public Person(string lastName, string firstName,
            string middleName)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }

        // фамилия, имя и отчество через пробел
        public string GetFIO()
        {
            return LastName + " " + FirstName + " " + MiddleName;
        }
    }
}