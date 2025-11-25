using System;
using System.Collections.Generic;
using System.Text;

namespace Task3
{
    internal class Teacher
    {
        // Property for teacher's name
        public string Name { get; set; }

        // Constructor
        public Teacher(string name)
        {
            Name = name;
        }

        // Virtual method that can be overridden by derived classes
        public virtual void Teaching()
        {
            Console.WriteLine($"{Name} teaches in English");
        }

        // Final method that cannot be overridden by any child classes
        // (In C#, non-virtual methods cannot be overridden)
        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}'s salary information is confidential and managed by HR department.");
        }
    }

    // Derived class NepaliTeacher - overrides Teaching() method
    internal class NepaliTeacher : Teacher
    {
        public NepaliTeacher(string name) : base(name)
        {
        }

        // Override the Teaching() method to provide specific behavior
        public override void Teaching()
        {
            Console.WriteLine($"{Name} teaches in Nepali language");
        }

        // Note: SalaryInfo() cannot be overridden because it's not virtual in base class
    }

    // Derived class EnglishTeacher - does not override Teaching() method
    internal class EnglishTeacher : Teacher
    {
        public EnglishTeacher(string name) : base(name)
        {
        }

        // This class inherits the base Teaching() method without overriding it
        // It can have its own additional methods if needed
        public void SpecializedEnglishMethod()
        {
            Console.WriteLine($"{Name} specializes in advanced English literature and grammar");
        }

        // Note: SalaryInfo() cannot be overridden because it's not virtual in base class
    }
}
