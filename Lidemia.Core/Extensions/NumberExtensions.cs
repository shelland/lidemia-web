// Created on 08/12/2026 20:12 by Laserson

namespace Lidemia.Core.Extensions;

public static class NumberExtensions
{
    public static int ToSafeQuantity(this int quantity, int maxValue = 1000)
    {
        if (quantity < 0)
        {
            return 1;
        }

        if (quantity > maxValue)
        {
            return maxValue;
        }

        return quantity;
    }
}