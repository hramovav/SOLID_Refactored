using SOLID.Fundamentals.Refactored.Abstractions;

namespace SOLID.Fundamentals.Refactored.Accounts;

public class Bank
{
    public void ProcessWithdrawal(IWithdrawableAccount account, decimal amount)
    {
        try
        {
            account.Withdraw(amount);
            Console.WriteLine($"Successfully withdrew {amount}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Withdrawal failed: {ex.Message}");
        }
    }

    public void Transfer(IWithdrawableAccount from, IAccount to, decimal amount)
    {
        from.Withdraw(amount);
        to.Deposit(amount);
    }
}
