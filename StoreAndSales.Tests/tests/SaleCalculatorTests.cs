using Microsoft.VisualStudio.TestTools.UnitTesting;
using StoreAndSalesLibrary.Calculations;
using System.Collections.Generic;

namespace StoreAndSales.Tests
{
    [TestClass]
    public class SaleCalculatorTests
    {
        [TestMethod]
        public void LineTotal_IsQuantityTimesPrice()
        {
            Assert.AreEqual(75m, SaleCalculator.LineTotal(5, 15m));
        }

        [TestMethod]
        public void Subtotal_SumsAllLines_AndEmptyIsZero()
        {
            var lines = new List<SaleLine>
            {
                new SaleLine { Quantity = 2, Price = 10m },
                new SaleLine { Quantity = 3, Price = 5.5m }
            };
            Assert.AreEqual(36.5m, SaleCalculator.Subtotal(lines));
            Assert.AreEqual(0m, SaleCalculator.Subtotal(new List<SaleLine>()));
        }

        [TestMethod]
        public void NetTotal_WithoutDiscount_EqualsSubtotal()
        {
            Assert.AreEqual(1000m, SaleCalculator.NetTotal(1000m, 0m));
        }

        [TestMethod]
        public void NetTotal_SubtractsDiscount()
        {
            Assert.AreEqual(900m, SaleCalculator.NetTotal(1000m, 100m));
        }

        [TestMethod]
        public void IsSettled_FalseOnlyWhenDiscountPresentAndNotMarkedAsDiscount()
        {
            Assert.IsTrue(SaleCalculator.IsSettled(0m, false));
            Assert.IsTrue(SaleCalculator.IsSettled(100m, true));
            Assert.IsFalse(SaleCalculator.IsSettled(100m, false));
        }

        [TestMethod]
        public void PreviewTotal_SubtractsDiscount()
        {
            Assert.AreEqual(800m, SaleCalculator.PreviewTotal(1000m, 200m));
        }
    }
}
