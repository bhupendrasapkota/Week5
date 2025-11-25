Console.WriteLine("Abstract Vehicle Class");
Console.WriteLine("==========================");
Console.WriteLine();

// Create objects of both derived classes
Car myCar = new Car();
Bike myBike = new Bike();

Console.WriteLine("=== Car ===");
Console.WriteLine("Calling Display() method:");
myCar.Display(); // Calls concrete method from abstract base class

Console.WriteLine("Starting the car:");
myCar.StartEngine(); // Calls overridden abstract method

Console.WriteLine("Stopping the car:");
myCar.StopEngine(); // Calls overridden abstract method
Console.WriteLine();

Console.WriteLine("=== Bike ===");
Console.WriteLine("Calling Display() method:");
myBike.Display(); // Calls concrete method from abstract base class

Console.WriteLine("Starting the bike:");
myBike.StartEngine(); // Calls overridden abstract method

Console.WriteLine("Stopping the bike:");
myBike.StopEngine(); // Calls overridden abstract method
Console.WriteLine();

Console.WriteLine("=== Polymorphism with Abstract Class ===");
// Demonstrate polymorphism using abstract base class reference
Vehicle[] vehicles = { myCar, myBike };

foreach (Vehicle vehicle in vehicles)
{
    Console.WriteLine($"Processing vehicle of type: {vehicle.GetType().Name}");
    vehicle.Display(); // Calls concrete method
    vehicle.StartEngine(); // Calls appropriate overridden method
    vehicle.StopEngine(); // Calls appropriate overridden method
    Console.WriteLine();
}

Console.WriteLine("Task completed successfully!");
