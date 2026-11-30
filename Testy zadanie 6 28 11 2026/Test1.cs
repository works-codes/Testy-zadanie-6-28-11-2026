using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Zadanie_6_28_11_2026;

namespace Testy_zadanie_6_28_11_2026
{
    [TestClass]
    public class ShoppingCartsTests
    {
        [TestMethod]
        public void GetTotalPrice_EmptyCart_ReturnsZero()
        {
            // Arrange
            var cart = new ShoppingCart();

            // Act
            decimal total = cart.GetTotalPrice();

            //Assert
            Assert.AreEqual(0m, total);
        }

        [TestMethod]
        public void GetTotalPrice_AfterAddingProducts_ReturnsCorrectSum()
        {
            // Arrange
            var cart = new ShoppingCart();
            cart.AddProduct("Chelep", 5.50m);
            cart.AddProduct("Mleko", 4.20m);
            cart.AddProduct("Masło", 7.30m);
            // Act
            decimal total = cart.GetTotalPrice();

            // Assert
            Assert.AreEqual(17.00m, total);
        }

        [TestMethod]
        public void AddProduct_ZeroPrice_ThrowsArgumentExamption()
        {
            // Arrange
            var cart = new ShoppingCart();

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(() => cart.AddProduct("Woda", 0m));
        }

        [TestMethod]
        public void AddProduct_NegativePrice_ThrowsArgumentException()
        {
            // Arrange
            var cart = new ShoppingCart();
            //Act & Assert
            Assert.ThrowsExactly<ArgumentException>(() => cart.AddProduct("Sok", -5.00m));
        }
        public void TestMethod1()
        {
        }
    }
}
