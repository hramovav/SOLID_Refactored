namespace SOLID.Fundamentals.Refactored.Abstractions;

public interface IAccount
{
    decimal Balance { get; }
    void Deposit(decimal amount);
    decimal CalculateInterest();
}
