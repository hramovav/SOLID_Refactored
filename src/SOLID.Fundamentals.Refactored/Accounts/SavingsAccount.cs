using SOLID.Fundamentals.Refactored.Abstractions;

namespace SOLID.Fundamentals.Refactored.Accounts;

public class SavingsAccount : AccountBase, IWithdrawableAccount
{
    public decimal MinimumBalance { get; } = 100m;

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        if (Balance - amount < MinimumBalance)
        {
            throw new InvalidOperationException("Cannot go below minimum balance.");
        }

        Balance -= amount;
    }
}
