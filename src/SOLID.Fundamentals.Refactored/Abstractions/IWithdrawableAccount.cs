namespace SOLID.Fundamentals.Refactored.Abstractions;

public interface IWithdrawableAccount : IAccount
{
    void Withdraw(decimal amount);
}
