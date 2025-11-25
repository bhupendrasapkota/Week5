Console.WriteLine("Abstract ElectronicDevice Class ");
Console.WriteLine("===================================");
Console.WriteLine();

try
{
    // Create objects of derived classes
    Smartphone myPhone = new Smartphone("Apple", 999.99m, "iOS");
    Laptop myLaptop = new Laptop("Dell", 1299.50m, "Intel Core i7", 16);

    Console.WriteLine("=== Individual Device ===");
    
    // Call ShowInfo() method on smartphone
    Console.WriteLine("Smartphone Details:");
    myPhone.ShowInfo();

    // Call ShowInfo() method on laptop
    Console.WriteLine("Laptop Details:");
    myLaptop.ShowInfo();

    Console.WriteLine("=== Property Access ===");
    
    // Demonstrate property access (encapsulation)
    Console.WriteLine("Accessing properties directly:");
    Console.WriteLine($"Smartphone Brand: {myPhone.Brand}");
    Console.WriteLine($"Smartphone Price: ${myPhone.Price:F2}");
    Console.WriteLine($"Laptop Brand: {myLaptop.Brand}");
    Console.WriteLine($"Laptop Price: ${myLaptop.Price:F2}");
    Console.WriteLine();

    Console.WriteLine("=== Property Modification ===");
    
    // Demonstrate property modification
    myPhone.Price = 899.99m;
    myLaptop.Brand = "HP";
    
    Console.WriteLine("After modifying properties:");
    Console.WriteLine($"Updated Smartphone Price: ${myPhone.Price:F2}");
    Console.WriteLine($"Updated Laptop Brand: {myLaptop.Brand}");
    Console.WriteLine();

    Console.WriteLine("=== Polymorphism with Abstract Class ===");
    
    // Demonstrate polymorphism using abstract base class reference
    ElectronicDevice[] devices = { myPhone, myLaptop };

    foreach (ElectronicDevice device in devices)
    {
        Console.WriteLine($"Processing device of type: {device.GetType().Name}");
        device.ShowInfo(); // Calls appropriate overridden method
    }

    Console.WriteLine("=== Encapsulation Validation ===");
    
    // Demonstrate price validation (encapsulation with business logic)
    Console.WriteLine("Testing price validation...");
    try
    {
        myPhone.Price = -100; // This should throw an exception
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Validation successful: {ex.Message}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("ElectronicDevice completed successfully!");
