namespace SOLID.Fundamentals.Refactored.Accounts;

public class FixedDepositAccount : AccountBase
{
    public DateTime MaturityDate { get; }

    public FixedDepositAccount(DateTime maturityDate)
    {
        MaturityDate = maturityDate;
    }

    public bool CanRedeem(DateTime currentDate) => currentDate >= MaturityDate;

    public void Redeem(decimal amount, DateTime currentDate)
    {
        if (!CanRedeem(currentDate))
        {
            throw new InvalidOperationException("Cannot redeem before maturity date.");
        }

        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient funds.");
        }

        Balance -= amount;
    }

    public override decimal CalculateInterest() => Balance * 0.05m;
}
