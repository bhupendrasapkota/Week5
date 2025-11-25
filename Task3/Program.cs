using Task3;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Printer Class - Method Overloading Demo");
        Console.WriteLine("======================================");
        Console.WriteLine();

        // Create an instance of the Printer class
        Printer printer = new Printer();

        // Call the first overloaded method: Print(string message)
        Console.WriteLine("1. Calling Print(string message):");
        printer.Print("Hello, World!");
        printer.Print("Welcome to C# programming!");
        Console.WriteLine();

        // Call the second overloaded method: Print(int number)
        Console.WriteLine("2. Calling Print(int number):");
        printer.Print(42);
        printer.Print(2024);
        Console.WriteLine();

        // Call the third overloaded method: Print(string message, int count)
        Console.WriteLine("3. Calling Print(string message, int count):");
        printer.Print("C# is awesome!", 3);
        Console.WriteLine();
        printer.Print("Method overloading rocks!", 2);

        Console.WriteLine();
        Console.WriteLine("Printer demo completed successfully!");
        Console.WriteLine();

        // Teacher Class Inheritance and Method Overriding Demo
        Console.WriteLine("========================================");
        Console.WriteLine("Teacher Class - Inheritance");
        Console.WriteLine("========================================");
        Console.WriteLine();

        // Create objects of derived classes
        NepaliTeacher nepaliTeacher = new NepaliTeacher("Mr. Aarya Ghimire");
        EnglishTeacher englishTeacher = new EnglishTeacher("Ms. Ramesh Sapkota");

        Console.WriteLine("=== NepaliTeacher ===");
        Console.WriteLine($"Teacher Name: {nepaliTeacher.Name}");
        nepaliTeacher.Teaching(); // Calls overridden method
        nepaliTeacher.SalaryInfo(); // Calls sealed method from base class
        Console.WriteLine();

        Console.WriteLine("=== EnglishTeacher ===");
        Console.WriteLine($"Teacher Name: {englishTeacher.Name}");
        englishTeacher.Teaching(); // Calls base class method (not overridden)
        englishTeacher.SalaryInfo(); // Calls sealed method from base class
        englishTeacher.SpecializedEnglishMethod(); // Calls additional method
        Console.WriteLine();

        // Demonstrate polymorphism
        Console.WriteLine("=== Polymorphism ===");
        Teacher[] teachers = { nepaliTeacher, englishTeacher };

        foreach (Teacher teacher in teachers)
        {
            Console.WriteLine($"Processing teacher: {teacher.Name}");
            teacher.Teaching(); // Calls appropriate overridden or base method
            teacher.SalaryInfo(); // Always calls base class sealed method
            Console.WriteLine();
        }

        Console.WriteLine("Task completed successfully!");
    }
}
