
using System;
using ShoppingApp;
using Xunit;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator _calculator =
            new DiscountCalculator();

        // Test 1: Standard Discount
        [Fact]
        public void CalculateFinalPrice_With10PercentDiscount_Returns900()
        {
            decimal result =
                _calculator.CalculateFinalPrice(1000m, 10m);

            Assert.Equal(900m, result);
        }

        // Test 2: Zero Discount
        [Fact]
        public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
        {
            decimal result =
                _calculator.CalculateFinalPrice(1000m, 0m);

            Assert.Equal(1000m, result);
        }

        // Test 3: Invalid Discount Exception
        [Fact]
        public void CalculateFinalPrice_With120PercentDiscount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                _calculator.CalculateFinalPrice(1000m, 120m);
            });
        }
    }
}
