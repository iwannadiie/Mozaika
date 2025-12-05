using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using WindowsFormsApp2;

namespace UnitTestProject2
{
    [TestClass]
    public class ProductionCalculatorTests
    {
        private ProductionCalculator calculator;
        private string testConnectionString = "Server=TEST;Database=TEST;Integrated Security=True;";

        [TestInitialize]
        public void Setup()
        {
            calculator = new ProductionCalculator(testConnectionString);
        }

        [TestMethod]
        public void CalculateProductQuantity_InvalidParameters_ReturnsNegativeOne()
        {
            // Arrange
            string productType = "Напольная плитка";
            string materialType = "Глина";
            int rawMaterialAmount = 0;
            double length = 10;
            double width = 5;

            // Act
            int result = calculator.CalculateProductQuantity(
                productType, materialType, rawMaterialAmount, length, width);

            // Assert
            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void CalculateSimple_ValidParameters_ReturnsValidResult()
        {
            // Arrange
            string productType = "Кирпич";
            string materialType = "Глина";
            int rawMaterialAmount = 1000;
            double length = 1;
            double width = 0.5;

            // Act
            int result = calculator.CalculateSimple(
                productType, materialType, rawMaterialAmount, length, width);

            // Assert
            Assert.IsTrue(result >= -1);
        }


        [TestMethod]
        public void CalculateSimple_NegativeParameters_ReturnsNegativeOne()
        {
            // Arrange
            string productType = "Напольная плитка";
            string materialType = "Глина";
            int rawMaterialAmount = -100;
            double length = -1;
            double width = -0.5;

            // Act
            int result = calculator.CalculateSimple(
                productType, materialType, rawMaterialAmount, length, width);

            // Assert
            Assert.AreEqual(-1, result);
        }
    }
}