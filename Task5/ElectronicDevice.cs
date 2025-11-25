// Abstract class ElectronicDevice with encapsulation and abstract methods
abstract class ElectronicDevice
{
    // Private fields (encapsulation)
    private string brand;
    private decimal price;

    // Constructor to initialize Brand and Price
    public ElectronicDevice(string brand, decimal price)
    {
        this.brand = brand;
        this.price = price;
    }

    // Public property for Brand (encapsulation - access to private field)
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    // Public property for Price (encapsulation - access to private field)
    public decimal Price
    {
        get { return price; }
        set 
        { 
            if (value < 0)
                throw new ArgumentException("Price cannot be negative");
            price = value; 
        }
    }

    // Abstract method that must be implemented by derived classes
    public abstract void ShowInfo();
}

// Example derived class Smartphone to demonstrate the abstract class
class Smartphone : ElectronicDevice
{
    private string operatingSystem;

    public Smartphone(string brand, decimal price, string operatingSystem) 
        : base(brand, price)
    {
        this.operatingSystem = operatingSystem;
    }

    public string OperatingSystem
    {
        get { return operatingSystem; }
        set { operatingSystem = value; }
    }

    // Implementation of abstract method ShowInfo
    public override void ShowInfo()
    {
        Console.WriteLine("=== Smartphone Information ===");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: ${Price:F2}");
        Console.WriteLine($"Operating System: {OperatingSystem}");
        Console.WriteLine();
    }
}

// Example derived class Laptop to demonstrate the abstract class
class Laptop : ElectronicDevice
{
    private string processor;
    private int ramSize;

    public Laptop(string brand, decimal price, string processor, int ramSize) 
        : base(brand, price)
    {
        this.processor = processor;
        this.ramSize = ramSize;
    }

    public string Processor
    {
        get { return processor; }
        set { processor = value; }
    }

    public int RamSize
    {
        get { return ramSize; }
        set { ramSize = value; }
    }

    // Implementation of abstract method ShowInfo
    public override void ShowInfo()
    {
        Console.WriteLine("=== Laptop Information ===");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: ${Price:F2}");
        Console.WriteLine($"Processor: {Processor}");
        Console.WriteLine($"RAM: {RamSize} GB");
        Console.WriteLine();
    }
}