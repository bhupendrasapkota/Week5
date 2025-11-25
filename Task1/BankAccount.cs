class BankAccount 
{
    // Private fields
    private readonly string accountNumber;
    private double balance;

    // Constructor to initialize account number and balance
    public BankAccount(string accountNumber, double initialBalance = 0)
    {
        this.accountNumber = accountNumber;
        Balance = initialBalance; // Use property to enforce validation
    }

    // Public property for AccountNumber - only get, no set
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public property for Balance with validation and private set
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Balance cannot be negative.");
            }
            balance = value;
        }
    }

    // Method to deposit money
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Deposit amount must be greater than zero.");
        }
        Balance += amount;
        Console.WriteLine($"Deposited ${amount:F2}. New balance: ${Balance:F2}");
    }

    // Method to withdraw money
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Withdrawal amount must be greater than zero.");
        }
        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient funds for withdrawal.");
        }
        Balance -= amount;
        Console.WriteLine($"Withdrew ${amount:F2}. New balance: ${Balance:F2}");
    }
}
