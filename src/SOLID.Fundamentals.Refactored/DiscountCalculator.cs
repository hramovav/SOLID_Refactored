using SOLID.Fundamentals.Refactored.Discounts;
using SOLID.Fundamentals.Refactored.Shipping;

namespace SOLID.Fundamentals.Refactored;

public class DiscountCalculator
{
    private readonly IReadOnlyDictionary<string, IDiscountStrategy> _discountStrategies;
    private readonly IReadOnlyDictionary<string, IShippingCostStrategy> _shippingStrategies;

    public DiscountCalculator(
        IEnumerable<IDiscountStrategy> discountStrategies,
        IEnumerable<IShippingCostStrategy> shippingStrategies)
    {
        _discountStrategies = discountStrategies.ToDictionary(x => x.CustomerType, StringComparer.OrdinalIgnoreCase);
        _shippingStrategies = shippingStrategies.ToDictionary(x => x.ShippingMethod, StringComparer.OrdinalIgnoreCase);
    }

    public decimal CalculateDiscount(string customerType, decimal orderAmount)
    {
        if (_discountStrategies.TryGetValue(customerType, out var strategy))
        {
            return strategy.Calculate(orderAmount);
        }

        return 0;
    }

    public decimal CalculateShippingCost(string shippingMethod, decimal weight, string destination)
    {
        if (_shippingStrategies.TryGetValue(shippingMethod, out var strategy))
        {
            return strategy.Calculate(weight, destination);
        }

        return 0;
    }
}
