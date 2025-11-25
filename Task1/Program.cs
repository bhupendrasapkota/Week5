Console.WriteLine("Bank Account");
Console.WriteLine("================");

try
{
    // Create a BankAccount object with account number and initial balance
    BankAccount account = new BankAccount("ACC-001", 100.00);

    // Display the account number
    Console.WriteLine($"Account Number: {account.AccountNumber}");
    Console.WriteLine($"Initial Balance: ${account.Balance:F2}");
    Console.WriteLine();

    // Deposit money
    Console.WriteLine("Performing deposit...");
    account.Deposit(250.50);
    Console.WriteLine();

    // Withdraw money
    Console.WriteLine("Performing withdrawal...");
    account.Withdraw(75.25);
    Console.WriteLine();

    // Print the remaining balance
    Console.WriteLine($"Final Balance: ${account.Balance:F2}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
