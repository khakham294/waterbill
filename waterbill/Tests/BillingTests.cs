using System;
using Xunit;
using waterbill;

namespace waterbill.Tests
{
    public class BillingTests
    {
        [Theory]
        [InlineData(5, CustomerType.Household, 5 * 5973 + 597.3)] // up to 10 m3 -> 5.973k VND/m3
        [InlineData(12, CustomerType.Household, 10 * 5973 + 2 * 7052 + 597.3)] // 10 + 2 m3
        [InlineData(25, CustomerType.Household, 10 * 5973 + 10 * 7052 + 5 * 8699 + 597.3)]
        [InlineData(35, CustomerType.Household, 10 * 5973 + 10 * 7052 + 10 * 8699 + 5 * 15929 + 597.3)]
        [InlineData(50, CustomerType.Production, 50 * 11615 + 1161.5)]
        [InlineData(20, CustomerType.Administrative, 20 * 9955 + 995.5)]
        [InlineData(10, CustomerType.Business, 10 * 22068 + 2206.8)]
        public void CalculateBill_ReturnsExpectedRoundedTotal(double cubicMeters, CustomerType type, double expected)
        {
            // Act
            var result = BillingCalculator.CalculateTotal(cubicMeters, type);

            // Assert - allow small rounding differences
            Assert.Equal(Math.Round(expected, 1), Math.Round(result, 1));
        }
    }
}
