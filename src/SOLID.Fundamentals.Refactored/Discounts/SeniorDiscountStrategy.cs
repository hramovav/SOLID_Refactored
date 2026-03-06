namespace SOLID.Fundamentals.Refactored.Discounts;

public class SeniorDiscountStrategy : IDiscountStrategy
{
    public string CustomerType => "Senior";
    public decimal Calculate(decimal orderAmount) => orderAmount * 0.07m;
}
