class Vehicle 
{
    // Properties
    public string Brand { get; set; }
    public int Speed { get; set; }

    // Constructor
    public Vehicle(string brand)
    {
        Brand = brand;
        Speed = 0;
    }

    // Methods
    public virtual void Start()
    {
        Console.WriteLine($"{Brand} vehicle is starting...");
        Speed = 10; // Default starting speed
    }

    public virtual void Stop()
    {
        Console.WriteLine($"{Brand} vehicle is stopping...");
        Speed = 0;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Current Speed: {Speed} km/h");
    }
}

// Derived class Car
class Car : Vehicle
{
    // Unique field for Car
    public int Seats { get; set; }

    // Constructor
    public Car(string brand, int seats) : base(brand)
    {
        Seats = seats;
    }

    // Override DisplayInfo to include unique field
    public override void DisplayInfo()
    {
        Console.WriteLine("=== Car Information ===");
        base.DisplayInfo(); // Call base class method
        Console.WriteLine($"Number of Seats: {Seats}");
        Console.WriteLine();
    }
}

// Derived class Motorcycle
class Motorcycle : Vehicle
{
    // Unique field for Motorcycle
    public bool HasSidecar { get; set; }

    // Constructor
    public Motorcycle(string brand, bool hasSidecar) : base(brand)
    {
        HasSidecar = hasSidecar;
    }

    // Override DisplayInfo to include unique field
    public override void DisplayInfo()
    {
        Console.WriteLine("=== Motorcycle Information ===");
        base.DisplayInfo(); // Call base class method
        Console.WriteLine($"Has Sidecar: {(HasSidecar ? "Yes" : "No")}");
        Console.WriteLine();
    }
}