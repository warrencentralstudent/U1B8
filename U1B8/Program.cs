using System;

Console.WriteLine("╔══════════════════════════════════════╗");
Console.WriteLine("║        🏦 Welcome to SafeBank        ║");
Console.WriteLine("╚══════════════════════════════════════╝");
Console.WriteLine();

// Step 1: Create the bank account
var account = new BankAccount("Student", 100.00m);
Console.WriteLine($"Account created for {account.AccountHolder} with {account.Balance:C}\n");

bool running = true;

while (running)
{
    Console.WriteLine("\n===== SafeBank Menu =====");
    Console.WriteLine("[1] Check Balance");
    Console.WriteLine("[2] Deposit");
    Console.WriteLine("[3] Withdraw");
    Console.WriteLine("[4] Transaction History");
    Console.WriteLine("[5] Exit");
    Console.Write("Choice: ");

    string input = Console.ReadLine();
    if (!int.TryParse(input, out int choice))
    {
        Console.WriteLine("Invalid choice. Enter 1-5.");
        continue;
    }

    switch (choice)
    {
        case 1: // Check Balance
            Console.WriteLine($"Your balance is: {account.Balance:C}");
            break;

        case 2: // Deposit
            Console.Write("Enter deposit amount: $");
            string depositInput = Console.ReadLine();
            if (!decimal.TryParse(depositInput, out decimal depositAmount))
            {
                Console.WriteLine("Invalid amount. Please enter a number.");
                break;
            }

            try
            {
                account.Deposit(depositAmount);
                Console.WriteLine($"Deposit successful! New balance: {account.Balance:C}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"❌ Deposit failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Unexpected error: {ex.Message}");
            }
            break;

        case 3: // Withdraw
            Console.Write("Enter withdrawal amount: $");
            string withdrawInput = Console.ReadLine();
            if (!decimal.TryParse(withdrawInput, out decimal withdrawAmount))
            {
                Console.WriteLine("Invalid amount. Please enter a number.");
                break;
            }

            try
            {
                account.Withdraw(withdrawAmount);
                Console.WriteLine($"Withdrawal successful! New balance: {account.Balance:C}");
            }
            catch (InsufficientFundsException ex)
            {
                decimal shortfall = ex.AttemptedAmount - ex.CurrentBalance;
                Console.WriteLine($"❌ Insufficient funds: Tried to withdraw {ex.AttemptedAmount:C}, but only {ex.CurrentBalance:C} available. Shortfall: {shortfall:C}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"❌ Withdrawal failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Unexpected error: {ex.Message}");
            }
            break;

        case 4: // Transaction History
            try
            {
                TransactionViewer.DisplayHistory();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to display history: {ex.Message}");
            }
            break;

        case 5: // Exit
            running = false;
            Console.WriteLine("Thanks for banking with SafeBank! 👋");
            break;

        default:
            Console.WriteLine("Invalid choice. Enter 1-5.");
            break;
    }
}