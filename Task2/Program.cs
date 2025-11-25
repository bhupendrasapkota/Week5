Console.WriteLine("Vehicle Inheritance");
Console.WriteLine("=======================");
Console.WriteLine();

// Create objects of both derived classes
Car myCar = new Car("Toyota", 5);
Motorcycle myMotorcycle = new Motorcycle("Harley-Davidson", false);

Console.WriteLine("Initial State:");
Console.WriteLine("--------------");

// Display initial information
myCar.DisplayInfo();
myMotorcycle.DisplayInfo();

Console.WriteLine("Starting Vehicles:");
Console.WriteLine("------------------");

// Call base class methods -  code reusability
myCar.Start();
myMotorcycle.Start();
Console.WriteLine();

Console.WriteLine("After Starting:");
Console.WriteLine("---------------");

// Display information after starting
myCar.DisplayInfo();
myMotorcycle.DisplayInfo();

Console.WriteLine("Stopping Vehicles:");
Console.WriteLine("------------------");

// Call base class methods -  code reusability
myCar.Stop();
myMotorcycle.Stop();
Console.WriteLine();

Console.WriteLine("After Stopping:");
Console.WriteLine("---------------");

// Display final information
myCar.DisplayInfo();
myMotorcycle.DisplayInfo();

Console.WriteLine("Demonstrating Polymorphism:");
Console.WriteLine("---------------------------");

// Create array of Vehicle references pointing to derived objects
Vehicle[] vehicles = { myCar, myMotorcycle };

foreach (Vehicle vehicle in vehicles)
{
    Console.WriteLine($"Processing {vehicle.Brand}:");
    vehicle.Start();
    vehicle.DisplayInfo();
    vehicle.Stop();
    Console.WriteLine();
}
