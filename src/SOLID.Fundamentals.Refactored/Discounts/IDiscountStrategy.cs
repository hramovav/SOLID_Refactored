namespace SOLID.Fundamentals.Refactored.Discounts;

public interface IDiscountStrategy
{
    string CustomerType { get; }
    decimal Calculate(decimal orderAmount);
}
