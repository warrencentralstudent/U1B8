
public class InsufficientFundsException : Exception
{
    public decimal AttemptedAmount { get; }
    public decimal CurrentBalance { get; }

    public InsufficientFundsException(decimal attempted, decimal balance)
        : base($"Insufficient funds. Attempted: {attempted:C}, Balance: {balance:C}")
    {
        AttemptedAmount = attempted;
        CurrentBalance = balance;
    }
}