using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class BatchCalculationForm : Form
    {
        public string connectionString = "Server=SEMERICH;Database=УП;Integrated Security=True;";

        public BatchCalculationForm()
        {
            InitializeComponent();
            LoadFilterTypes();
            LoadMaterials();

            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.ResizeRedraw = true;
        }

        internal void LoadFilterTypes()
        {
            // Очищаем и добавляем элементы в ComboBox для фильтра
            cmbFilter.Items.Clear();
            cmbFilter.Items.Add("Все типы");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Теперь типы берутся из самой таблицы Материалы
                    string query = "SEECT DISTINCT Тип FROM Материалы WHERE Тип IS NOT NULL ORDER BY Тип";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbFilter.Items.Add(reader["Тип"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов материалов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbFilter.SelectedIndex = 0; // Выбираем "Все типы" по умолчанию
        }

        internal void LoadMaterials()
        {
            mainPanel.Controls.Clear(); // Очищаем панель перед загрузкой

            string filterType = cmbFilter.SelectedItem?.ToString();
            string whereClause = "";

            if (!string.IsNullOrEmpty(filterType) && filterType != "Все типы")
            {
                whereClause = " AND m.Тип = @filterType";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Обновленный запрос с новой структурой таблицы
                    string query = $@"
                        SELECT 
                            m.ID_Материала,
                            m.Наименование,
                            m.Тип,
                            m.Минимальный_запас as МинимальноеКоличество,
                            m.Текущий_остаток as ТекущийОстаток,
                            m.Стоимость as Цена,
                            m.Единица_измерения,
                            m.Количество_в_упаковке
                        FROM Материалы m
                        WHERE 1=1 {whereClause}
                        ORDER BY m.Тип, m.Наименование";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(whereClause))
                        {
                            cmd.Parameters.AddWithValue("@filterType", filterType);
                        }

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            int yPos = 10;
                            decimal totalCost = 0;

                            while (reader.Read())
                            {
                                var materialPanel = CreateMaterialPanel(
                                    reader["Тип"]?.ToString() ?? "Не указан",
                                    reader["Наименование"].ToString(),
                                    reader.IsDBNull(3) ? 0 : reader.GetDecimal(3),
                                    reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                                    reader.IsDBNull(5) ? 0 : reader.GetDecimal(5),
                                    reader["Единица_измерения"].ToString(),
                                    reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                                    yPos
                                );

                                // Рассчитываем стоимость только если не хватает на складе
                                decimal materialPrice = reader.IsDBNull(5) ? 0 : reader.GetDecimal(5);
                                decimal packageQuantity = reader.IsDBNull(7) ? 1 : reader.GetDecimal(7);
                                decimal materialCost = CalculateMaterialCost(
                                    reader.IsDBNull(3) ? 0 : reader.GetDecimal(3),
                                    reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                                    materialPrice,
                                    packageQuantity
                                );

                                totalCost += materialCost;

                                // Обновляем стоимость партии в панели
                                UpdateBatchCostInPanel(materialPanel, materialCost);

                                mainPanel.Controls.Add(materialPanel);
                                yPos += 130;
                            }

                            // Обновляем общую стоимость
                            lblTotalCost.Text = $"Общая стоимость партии: {totalCost:F2} р";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal decimal CalculateMaterialCost(decimal minQuantity, decimal stockQuantity,
                                            decimal pricePerPackage, decimal packageQuantity)
        {
            // Рассчитываем стоимость только если не хватает на складе
            if (stockQuantity < minQuantity)
            {
                // Вычисляем, сколько не хватает
                decimal shortage = minQuantity - stockQuantity;

                // Вычисляем, сколько упаковок нужно (округляем вверх)
                decimal packagesNeeded = Math.Ceiling(shortage / packageQuantity);

                // Стоимость = количество упаковок * цена за упаковку
                return packagesNeeded * pricePerPackage;
            }

            return 0; // Если достаточно на складе, то стоимость 0
        }

        internal Panel CreateMaterialPanel(string type, string name, decimal minQuantity,
                                         decimal stockQuantity, decimal pricePerPackage,
                                         string unit, decimal packageQuantity, int yPos)
        {
            var panel = new Panel
            {
                Location = new Point(10, yPos),
                Size = new Size(940, 120),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 10)
            };

            // Заголовок материала
            var lblHeader = new Label
            {
                Text = $"{type} | {name}",
                Location = new Point(10, 10),
                Size = new Size(900, 25),
                Font = new Font("Comic Sans MS", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(84, 111, 148)
            };

            // Минимальное количество
            var lblMinQty = new Label
            {
                Text = $"Минимальное количество: {minQuantity:F2} {unit}",
                Location = new Point(10, 40),
                Size = new Size(300, 20),
                Font = new Font("Comic Sans MS", 9)
            };

            // Количество на складе
            var lblStockQty = new Label
            {
                Text = $"Количество на складе: {stockQuantity:F2} {unit}",
                Location = new Point(10, 65),
                Size = new Size(300, 20),
                Font = new Font("Comic Sans MS", 9)
            };

            // Цена за упаковку и размер упаковки
            var lblPrice = new Label
            {
                Text = $"Цена: {pricePerPackage:F2} р/упак (упаковка: {packageQuantity} {unit})",
                Location = new Point(10, 90),
                Size = new Size(400, 20),
                Font = new Font("Comic Sans MS", 9)
            };

            // Индикатор статуса и текст статуса
            bool isEnough = stockQuantity >= minQuantity;
            var statusIndicator = new Panel
            {
                Location = new Point(870, 15),
                Size = new Size(15, 15),
                BackColor = isEnough ? Color.LimeGreen : Color.OrangeRed,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblStatus = new Label
            {
                Text = isEnough ? "Достаточно на складе" : "Требуется заказ",
                Location = new Point(730, 15),
                Size = new Size(130, 20),
                Font = new Font("Comic Sans MS", 9),
                ForeColor = isEnough ? Color.Green : Color.Red
            };

            // Стоимость партии (будет обновляться после расчета)
            var lblBatchCost = new Label
            {
                Text = "Стоимость партии: 0,00 р",
                Location = new Point(350, 50),
                Size = new Size(300, 20),
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(84, 111, 148),
                Tag = "batchCost"
            };

            // Разделительная линия
            var separator = new Label
            {
                Text = "____________________________________________________________",
                Location = new Point(10, 110),
                Size = new Size(900, 2),
                ForeColor = Color.LightGray
            };

            panel.Controls.Add(lblHeader);
            panel.Controls.Add(lblMinQty);
            panel.Controls.Add(lblStockQty);
            panel.Controls.Add(lblPrice);
            panel.Controls.Add(statusIndicator);
            panel.Controls.Add(lblStatus);
            panel.Controls.Add(lblBatchCost);
            panel.Controls.Add(separator);

            return panel;
        }

        internal void UpdateBatchCostInPanel(Panel panel, decimal cost)
        {
            foreach (Control control in panel.Controls)
            {
                if (control is Label label && label.Tag != null && label.Tag.ToString() == "batchCost")
                {
                    label.Text = $"Стоимость партии: {cost:F2} р";
                    break;
                }
            }
        }

        internal void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMaterials(); // Перезагружаем материалы при изменении фильтра
        }

        internal void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}