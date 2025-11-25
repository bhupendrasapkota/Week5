// Abstract Vehicle class with abstract and concrete methods
abstract class Vehicle
{
    // Abstract methods that must be implemented by derived classes
    public abstract void StartEngine();
    public abstract void StopEngine();

    // Concrete method that can be used by all derived classes
    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}

// Derived class Car
class Car : Vehicle
{
    // Implementation of abstract method StartEngine
    public override void StartEngine()
    {
        Console.WriteLine("Car engine is starting... CHEAR CHEAR CHEAR!");
    }

    // Implementation of abstract method StopEngine
    public override void StopEngine()
    {
        Console.WriteLine("Car engine is stopping... Engine turned off safely.");
    }
}

// Derived class Bike
class Bike : Vehicle
{
    // Implementation of abstract method StartEngine
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine is starting... RUM RUM RUM!");
    }

    // Implementation of abstract method StopEngine
    public override void StopEngine()
    {
        Console.WriteLine("Bike engine is stopping... Engine switched off.");
    }
}