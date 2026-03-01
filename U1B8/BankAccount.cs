using System;
using System.IO;

public class BankAccount
{
    public string AccountHolder { get; }
    public decimal Balance { get; private set; }

    public BankAccount(string holder, decimal initialBalance)
    {
        AccountHolder = holder;
        Balance = initialBalance;
    }

    // Deposit method
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Deposit must be positive.");

        Balance += amount;
        LogTransaction("DEPOSIT", amount);
        Console.WriteLine($"💰 Deposited {amount:C}. New balance: {Balance:C}");
    }

    // Withdraw method
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal must be positive.");

        if (amount > Balance)
            throw new InsufficientFundsException(amount, Balance);

        Balance -= amount;
        LogTransaction("WITHDRAWAL", amount);
        Console.WriteLine($"💸 Withdrew {amount:C}. New balance: {Balance:C}");
    }

    // Private helper to log transactions
    private void LogTransaction(string type, decimal amount)
    {
        StreamWriter writer = null;
        try
        {
            writer = new StreamWriter("transactions.txt", true);
            writer.WriteLine($"{type}: {amount:C} | Balance: {Balance:C} | {DateTime.Now}");
        }
        finally
        {
            writer?.Close();
        }
    }
}