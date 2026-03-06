using SOLID.Fundamentals.Refactored.Abstractions;

namespace SOLID.Fundamentals.Refactored.Accounts;

public abstract class AccountBase : IAccount
{
    public decimal Balance { get; protected set; }

    public virtual void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        Balance += amount;
    }

    public virtual decimal CalculateInterest() => Balance * 0.01m;
}
