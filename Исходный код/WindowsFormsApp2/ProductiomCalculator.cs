using System;
using System.Data.SqlClient;

namespace WindowsFormsApp2
{
    public class ProductionCalculator
    {
        private string connectionString;

        public ProductionCalculator(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>
        /// Рассчитывает количество продукции на основе ваших таблиц
        /// </summary>
        public int CalculateProductQuantity(string productType, string materialType,
                                           int rawMaterialAmount, double length, double width)
        {
            if (rawMaterialAmount <= 0 || length <= 0 || width <= 0)
            {
                return -1;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Получаем материал ТОЧНЫМ совпадением
                    string actualMaterialType = GetExactMaterialType(conn, materialType);
                    if (string.IsNullOrEmpty(actualMaterialType))
                    {
                        Console.WriteLine($"Материал '{materialType}' не найден в базе данных");
                        return -1;
                    }

                    // 2. Получаем среднюю себестоимость продукции этого типа (для коэффициента)
                    double productCoefficient = GetProductCoefficient(conn, productType);

                    // 3. Получаем стоимость материала (для учета потерь)
                    double materialCost = GetMaterialCost(conn, actualMaterialType);

                    // 4. Получаем единицу измерения материала
                    string materialUnit = GetMaterialUnit(conn, actualMaterialType);

                    // 5. Рассчитываем площадь одной единицы продукции
                    double productArea = length * width; // м²

                    // 6. Рассчитываем расход материала на 1 м²
                    double baseMaterialPerSqm = 10.0; // кг/м²

                    // 7. Корректируем в зависимости от типа материала
                    double materialFactor = GetMaterialFactor(actualMaterialType);
                    double materialPerSqm = baseMaterialPerSqm * materialFactor;

                    // 8. Учитываем потери (5-10% в зависимости от материала)
                    double lossPercentage = GetLossPercentage(actualMaterialType);
                    double materialPerSqmWithLoss = materialPerSqm * (1 + lossPercentage / 100.0);

                    // 9. Рассчитываем материал на одну единицу продукции
                    double materialPerProduct = productArea * materialPerSqmWithLoss;

                    // 10. Если единица измерения не кг, конвертируем
                    double convertedRawMaterial = rawMaterialAmount;
                    if (materialUnit.ToLower() != "кг" && materialUnit.ToLower() != "kg")
                    {
                        convertedRawMaterial = ConvertToKilograms(rawMaterialAmount, materialUnit);
                    }

                    // 11. Рассчитываем количество продукции
                    if (materialPerProduct <= 0) return -1;

                    int productQuantity = (int)Math.Floor(convertedRawMaterial / materialPerProduct);

                    // ✅ ИСПРАВЛЕНО: возвращаем -1, если результат <= 0
                    return productQuantity > 0 ? productQuantity : -1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка расчета: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// Ищет точное соответствие материала в базе данных
        /// </summary>
        private string GetExactMaterialType(SqlConnection conn, string materialType)
        {
            try
            {
                // Сначала ищем точное совпадение
                string query = @"SELECT TOP 1 Тип 
                               FROM Материалы 
                               WHERE Тип = @materialType 
                               AND Тип IS NOT NULL";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@materialType", materialType);
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        return result.ToString();
                    }

                    // Если точного совпадения нет, ищем частичное
                    query = @"SELECT TOP 1 Тип 
                            FROM Материалы 
                            WHERE Тип LIKE @materialTypePattern 
                            AND Тип IS NOT NULL 
                            ORDER BY CASE 
                                WHEN Тип = @materialTypeExact THEN 1
                                WHEN Тип LIKE @materialTypeStart THEN 2
                                ELSE 3
                            END";

                    using (SqlCommand cmd2 = new SqlCommand(query, conn))
                    {
                        cmd2.Parameters.AddWithValue("@materialTypePattern", "%" + materialType + "%");
                        cmd2.Parameters.AddWithValue("@materialTypeExact", materialType);
                        cmd2.Parameters.AddWithValue("@materialTypeStart", materialType + "%");

                        object result2 = cmd2.ExecuteScalar();
                        return (result2 == null || result2 == DBNull.Value) ? "" : result2.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка поиска материала: {ex.Message}");
                return "";
            }
        }

        private double GetProductCoefficient(SqlConnection conn, string productType)
        {
            try
            {
                string query = @"SELECT AVG(Себестоимость) as AvgCost 
                               FROM Продукция 
                               WHERE Тип = @productType 
                               AND Себестоимость IS NOT NULL";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productType", productType);
                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return 1.0;

                    double avgCost = Convert.ToDouble(result);
                    return avgCost > 0 ? Math.Min(avgCost / 500.0, 2.0) : 1.0;
                }
            }
            catch
            {
                return 1.0;
            }
        }

        private double GetMaterialCost(SqlConnection conn, string materialType)
        {
            try
            {
                string query = @"SELECT AVG(Стоимость) as AvgCost 
                               FROM Материалы 
                               WHERE Тип = @materialType 
                               AND Стоимость > 0";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@materialType", materialType);
                    object result = cmd.ExecuteScalar();
                    return (result == null || result == DBNull.Value) ? 0 : Convert.ToDouble(result);
                }
            }
            catch
            {
                return 0;
            }
        }

        private string GetMaterialUnit(SqlConnection conn, string materialType)
        {
            try
            {
                string query = @"SELECT TOP 1 Единица_измерения 
                               FROM Материалы 
                               WHERE Тип = @materialType 
                               AND Единица_измерения IS NOT NULL";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@materialType", materialType);
                    object result = cmd.ExecuteScalar();
                    return (result == null) ? "кг" : result.ToString();
                }
            }
            catch
            {
                return "кг";
            }
        }

        public double GetMaterialFactor(string materialType)
        {
            // Коэффициент расхода материала на 1 м²
            materialType = materialType.ToLower();

            if (materialType.Contains("глина"))
                return 1.2; // Глина требует больше материала
            else if (materialType.Contains("песок") || materialType.Contains("месок"))
                return 0.8; // Песок требует меньше
            else
                return 1.0;
        }

        private double GetLossPercentage(string materialType)
        {
            // Процент потерь материала
            materialType = materialType.ToLower();

            if (materialType.Contains("глина"))
                return 8.0; // Глина имеет больше потерь
            else if (materialType.Contains("песок") || materialType.Contains("месок"))
                return 5.0; // Песок - средние потери
            else
                return 5.0;
        }

        public double ConvertToKilograms(double amount, string unit)
        {
            string unitLower = unit.ToLower().Trim();

            if (unitLower == "т" || unitLower == "тонн" || unitLower == "тонна")
                return amount * 1000;
            else if (unitLower == "ц" || unitLower == "центнер")
                return amount * 100;
            else if (unitLower == "г" || unitLower == "грамм")
                return amount / 1000;
            else if (unitLower == "кг" || unitLower == "kg")
                return amount;
            else
                return amount; // По умолчанию считаем, что это кг
        }

        /// <summary>
        /// Упрощенный расчет для тестирования
        /// </summary>
        public int CalculateSimple(string productType, string materialType,
                                  int rawMaterialAmount, double length, double width)
        {
            try
            {
                // Получаем точный тип материала из БД
                string actualMaterialType = "";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    actualMaterialType = GetExactMaterialType(conn, materialType);

                    if (string.IsNullOrEmpty(actualMaterialType))
                    {
                        Console.WriteLine($"Материал '{materialType}' не найден для упрощенного расчета");
                        return -1;
                    }
                }

                double materialFactor;
                string materialTypeLower = actualMaterialType.ToLower();

                if (materialTypeLower.Contains("глина"))
                    materialFactor = 1.2;
                else if (materialTypeLower.Contains("песок") || materialTypeLower.Contains("месок"))
                    materialFactor = 0.8;
                else
                    materialFactor = 1.0;

                double productArea = length * width;
                double baseConsumption = 10.0; // 10 кг на м²
                double lossFactor = materialTypeLower.Contains("глина") ? 1.08 : 1.05;

                double totalMaterialNeeded = productArea * baseConsumption * lossFactor * materialFactor;

                if (totalMaterialNeeded <= 0) return -1;

                int result = (int)Math.Floor(rawMaterialAmount / totalMaterialNeeded);
                return result > 0 ? result : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка упрощенного расчета: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// Проверяет существование материала в базе данных
        /// </summary>
        public bool MaterialExists(string materialType)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT COUNT(*) 
                                   FROM Материалы 
                                   WHERE Тип LIKE @materialType 
                                   AND Тип IS NOT NULL";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@materialType", "%" + materialType + "%");
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
    }
}