using System;

namespace EquipmentRental.Models
{
    public abstract class User
    {
        private static int _autoId = 1;

        public int Id { get; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public abstract int RentalLimit { get; }

        public User(string first, string last)
        {
            Id = _autoId++;
            FirstName = first;
            LastName = last;
        }
    }

    public class Student : User 
    { 
        public Student(string f, string l) : base (f, l) { }
        public override int RentalLimit { get { return 2; } }
    }

    public class Employee : User 
    {
        public Employee(string f, string l) : base(f, l) { }
        public override int RentalLimit { get { return 5; } }
    }
}
