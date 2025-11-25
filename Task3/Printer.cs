class Printer 
{
    // Overloaded method 1: Print a string message
    public void Print(string message)
    {
        Console.WriteLine($"Message: {message}");
    }

    // Overloaded method 2: Print an integer number
    public void Print(int number)
    {
        Console.WriteLine($"Number: {number}");
    }

    // Overloaded method 3: Print a string message multiple times
    public void Print(string message, int count)
    {
        Console.WriteLine($"Printing message '{message}' {count} times:");
        for (int i = 1; i <= count; i++)
        {
            Console.WriteLine($"  {i}. {message}");
        }
    }
}
