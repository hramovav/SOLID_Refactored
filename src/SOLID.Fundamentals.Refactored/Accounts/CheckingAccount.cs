using SOLID.Fundamentals.Refactored.Abstractions;

namespace SOLID.Fundamentals.Refactored.Accounts;

public class CheckingAccount : AccountBase, IWithdrawableAccount
{
    public decimal OverdraftLimit { get; } = 500m;

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        if (Balance - amount < -OverdraftLimit)
        {
            throw new InvalidOperationException("Overdraft limit exceeded.");
        }

        Balance -= amount;
    }
}
