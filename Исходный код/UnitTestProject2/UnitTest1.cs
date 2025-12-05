using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Reflection; 
using WindowsFormsApp2;

namespace UnitTestProject2
{
    [TestClass]
    public class MaterialCostCalculationTests
    {
        public BatchCalculationForm form;

        [TestInitialize]
        public void Setup()
        {
            form = new BatchCalculationForm();
        }

        // Вспомогательный метод для вызова приватного метода через reflection
        private decimal CallPrivateCalculateMaterialCost(
            decimal minQuantity,
            decimal stockQuantity,
            decimal pricePerPackage,
            decimal packageQuantity)
        {
            // Получаем тип BatchCalculationForm
            Type formType = typeof(BatchCalculationForm);

            // Получаем приватный метод CalculateMaterialCost
            MethodInfo methodInfo = formType.GetMethod(
                "CalculateMaterialCost",
                BindingFlags.NonPublic | BindingFlags.Instance,
                null,
                new Type[] {
                    typeof(decimal), typeof(decimal),
                    typeof(decimal), typeof(decimal)
                },
                null);

            if (methodInfo == null)
            {
                throw new InvalidOperationException(
                    "Метод CalculateMaterialCost не найден. " +
                    "Убедитесь что он существует и имеет правильную сигнатуру.");
            }

            // Вызываем метод
            object result = methodInfo.Invoke(
                form,
                new object[] { minQuantity, stockQuantity, pricePerPackage, packageQuantity });

            return (decimal)result;
        }

        [TestMethod]
        public void CalculateMaterialCost_StockSufficient_ReturnsZero()
        {
            // Arrange
            decimal minQuantity = 200;
            decimal stockQuantity = 1000; // Больше минимального
            decimal pricePerPackage = 4000;
            decimal packageQuantity = 25;

            // Act
            decimal cost = CallPrivateCalculateMaterialCost(
                minQuantity, stockQuantity, pricePerPackage, packageQuantity);

            // Assert
            Assert.AreEqual(0, cost);
        }

        [TestMethod]
        public void CalculateMaterialCost_StockInsufficient_ReturnsCorrectCost()
        {
            // Arrange
            decimal minQuantity = 300;
            decimal stockQuantity = 200; // Меньше минимального на 50
            decimal pricePerPackage = 5000;
            decimal packageQuantity = 50;

            // Ожидаемый расчет: не хватает 50, нужно 2 упаковки (50/25 = 2), стоимость = 2 * 500 = 1000
            decimal expectedCost = 1000;

            // Act
            decimal cost = CallPrivateCalculateMaterialCost(
                minQuantity, stockQuantity, pricePerPackage, packageQuantity);

            // Assert
            Assert.AreEqual(expectedCost, cost,
                $"Ожидалось: {expectedCost}, получено: {cost}. " +
                $"Расчет: min={minQuantity}, stock={stockQuantity}, price={pricePerPackage}, pack={packageQuantity}");
        }

        [TestMethod]
        public void CalculateMaterialCost_PartialPackage_ReturnsCostForFullPackage()
        {
            // Arrange
            decimal minQuantity = 100;
            decimal stockQuantity = 90; // Меньше минимального на 10
            decimal pricePerPackage = 300;
            decimal packageQuantity = 20;

            // Ожидаемый расчет: не хватает 10, нужно 1 упаковка (10/20 округляем вверх до 1), стоимость = 1 * 300 = 300
            decimal expectedCost = 300;

            // Act
            decimal cost = CallPrivateCalculateMaterialCost(
                minQuantity, stockQuantity, pricePerPackage, packageQuantity);

            // Assert
            Assert.AreEqual(expectedCost, cost);
        }

        [TestMethod]
        public void CalculateMaterialCost_ZeroMinQuantity_ReturnsZero()
        {
            // Arrange
            decimal minQuantity = 0;
            decimal stockQuantity = 50;
            decimal pricePerPackage = 500;
            decimal packageQuantity = 25;

            // Act
            decimal cost = CallPrivateCalculateMaterialCost(
                minQuantity, stockQuantity, pricePerPackage, packageQuantity);

            // Assert
            Assert.AreEqual(0, cost,
                "При нулевом минимальном количестве стоимость должна быть 0");
        }

        [TestMethod]
        public void CalculateMaterialCost_ZeroPackageQuantity_DivideByZeroSafe()
        {
            // Arrange
            decimal minQuantity = 100;
            decimal stockQuantity = 50;
            decimal pricePerPackage = 500;
            decimal packageQuantity = 0;

            // Act & Assert
            try
            {
                decimal cost = CallPrivateCalculateMaterialCost(
                    minQuantity, stockQuantity, pricePerPackage, packageQuantity);

                // Если не выброшено исключение, проверяем результат
                Assert.AreEqual(0, cost,
                    "При packageQuantity = 0 метод должен либо вернуть 0, либо бросить исключение");
            }
            catch (TargetInvocationException ex) when (ex.InnerException is DivideByZeroException)
            {
                // Ожидаемое поведение - исключение при делении на ноль
                Assert.IsTrue(true, "Выброшено ожидаемое исключение DivideByZeroException");
            }
            catch (Exception ex)
            {
                // Любое другое исключение
                Assert.Fail($"Неожиданное исключение: {ex.GetType().Name} - {ex.Message}");
            }
        }

        [TestMethod]
        public void CalculateMaterialCost_ExactPackageMatch_ReturnsCorrectCost()
        {
            // Arrange
            decimal minQuantity = 100;
            decimal stockQuantity = 75; // Не хватает ровно 25
            decimal pricePerPackage = 500;
            decimal packageQuantity = 25; // Нужна ровно 1 упаковка

            decimal expectedCost = 500; // 1 * 500

            // Act
            decimal cost = CallPrivateCalculateMaterialCost(
                minQuantity, stockQuantity, pricePerPackage, packageQuantity);

            // Assert
            Assert.AreEqual(expectedCost, cost);
        }

        [TestMethod]
        public void CalculateMaterialCost_LargeShortage_ReturnsCorrectCost()
        {
            // Arrange
            decimal minQuantity = 1000;
            decimal stockQuantity = 100; // Не хватает 900
            decimal pricePerPackage = 100;
            decimal packageQuantity = 50; // В упаковке 50 единиц

            // Нужно: 900 / 50 = 18 упаковок
            decimal expectedCost = 18 * 100; // 1800

            // Act
            decimal cost = CallPrivateCalculateMaterialCost(
                minQuantity, stockQuantity, pricePerPackage, packageQuantity);

            // Assert
            Assert.AreEqual(expectedCost, cost);
        }
    }
}