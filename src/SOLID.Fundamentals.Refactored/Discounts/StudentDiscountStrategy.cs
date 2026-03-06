namespace SOLID.Fundamentals.Refactored.Discounts;

public class StudentDiscountStrategy : IDiscountStrategy
{
    public string CustomerType => "Student";
    public decimal Calculate(decimal orderAmount) => orderAmount * 0.08m;
}
