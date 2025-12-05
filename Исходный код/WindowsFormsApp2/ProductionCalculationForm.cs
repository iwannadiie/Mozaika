using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class ProductionCalculationForm : Form
    {
        private string connectionString = "Server=SEMERICH;Database=УП;Integrated Security=True;";
        private ProductionCalculator productionCalculator;

        public ProductionCalculationForm()
        {
            InitializeComponent();
            productionCalculator = new ProductionCalculator(connectionString);

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.ResizeRedraw = true;
        }

        public void ProductionCalculationForm_Load(object sender, EventArgs e)
        {
            LoadProductTypes();
            LoadMaterialTypes();

            // Очищаем выбранные значения
            cmbProductType.SelectedIndex = -1;
            cmbMaterialType.SelectedIndex = -1;

            // Устанавливаем пустой текст
            cmbProductType.Text = "";
            cmbMaterialType.Text = "";
        }

        public void LoadProductTypes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT DISTINCT Тип 
                                   FROM Продукция 
                                   WHERE Тип IS NOT NULL AND Тип != ''
                                   ORDER BY Тип";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        cmbProductType.Items.Clear();

                        // Загружаем только реальные данные
                        while (reader.Read())
                        {
                            cmbProductType.Items.Add(reader["Тип"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов продукции: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadMaterialTypes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT DISTINCT Тип 
                                   FROM Материалы 
                                   WHERE Тип IS NOT NULL AND Тип != ''
                                   ORDER BY Тип";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        cmbMaterialType.Items.Clear();

                        while (reader.Read())
                        {
                            string materialType = reader["Тип"].ToString();
                            cmbMaterialType.Items.Add(materialType);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов материалов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Валидация - проверяем, что что-то выбрано
            if (cmbProductType.SelectedIndex < 0 || cmbProductType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип продукции", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProductType.Focus();
                return;
            }

            if (cmbMaterialType.SelectedIndex < 0 || cmbMaterialType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип материала", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMaterialType.Focus();
                return;
            }

            // Проверка количества сырья
            if (string.IsNullOrWhiteSpace(txtRawMaterialAmount.Text))
            {
                MessageBox.Show("Введите количество сырья", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRawMaterialAmount.Focus();
                return;
            }

            if (!int.TryParse(txtRawMaterialAmount.Text, out int rawMaterialAmount) || rawMaterialAmount <= 0)
            {
                MessageBox.Show("Введите корректное количество сырья (целое положительное число)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtRawMaterialAmount.Focus();
                txtRawMaterialAmount.SelectAll();
                return;
            }

            // Проверка длины
            if (string.IsNullOrWhiteSpace(txtLength.Text))
            {
                MessageBox.Show("Введите длину", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLength.Focus();
                return;
            }

            if (!double.TryParse(txtLength.Text.Replace('.', ','), out double length) || length <= 0)
            {
                MessageBox.Show("Введите корректную длину (положительное число)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLength.Focus();
                txtLength.SelectAll();
                return;
            }

            // Проверка ширины
            if (string.IsNullOrWhiteSpace(txtWidth.Text))
            {
                MessageBox.Show("Введите ширину", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtWidth.Focus();
                return;
            }

            if (!double.TryParse(txtWidth.Text.Replace('.', ','), out double width) || width <= 0)
            {
                MessageBox.Show("Введите корректную ширину (положительное число)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtWidth.Focus();
                txtWidth.SelectAll();
                return;
            }

            try
            {
                // Получаем выбранные значения
                string productType = cmbProductType.SelectedItem.ToString();
                string materialType = cmbMaterialType.SelectedItem.ToString();

                // Отладочная информация
                Console.WriteLine($"Параметры расчета:");
                Console.WriteLine($"  Тип продукции: {productType}");
                Console.WriteLine($"  Материал: {materialType}");
                Console.WriteLine($"  Количество сырья: {rawMaterialAmount}");
                Console.WriteLine($"  Длина: {length} м");
                Console.WriteLine($"  Ширина: {width} м");

                // Выполняем расчет
                int productQuantity = productionCalculator.CalculateProductQuantity(
                    productType,
                    materialType,
                    rawMaterialAmount,
                    length,
                    width);

                Console.WriteLine($"Результат основного расчета: {productQuantity}");

                // Если основной метод не сработал, используем упрощенный
                if (productQuantity < 0)
                {
                    Console.WriteLine("Используем упрощенный расчет...");
                    productQuantity = productionCalculator.CalculateSimple(
                        productType,
                        materialType,
                        rawMaterialAmount,
                        length,
                        width);

                    Console.WriteLine($"Результат упрощенного расчета: {productQuantity}");
                }

                // Отображаем результат
                if (productQuantity < 0)
                {
                    lblResult.Text = "Ошибка расчета";
                    lblResult.ForeColor = Color.Red;
                    lblResultDetails.Text = "Не удалось выполнить расчет. Проверьте введенные данные.";
                }
                else
                {
                    lblResult.Text = $"Можно произвести: {productQuantity} шт.";
                    lblResult.ForeColor = Color.FromArgb(84, 111, 148);

                    // Детали расчета
                    double area = length * width;
                    lblResultDetails.Text = $"Расчет:\n" +
                                          $"Тип продукции: {productType}\n" +
                                          $"Материал: {materialType}\n" +
                                          $"Количество сырья: {rawMaterialAmount}\n" +
                                          $"Размер: {length}м × {width}м = {area:0.00}м²\n" +
                                          $"Результат: {productQuantity} единиц продукции";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчете: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"ERROR: {ex.Message}\n{ex.StackTrace}");
            }
        }

        public void btnClear_Click(object sender, EventArgs e)
        {
            // Очистка формы
            cmbProductType.SelectedIndex = -1;
            cmbMaterialType.SelectedIndex = -1;
            cmbProductType.Text = "";
            cmbMaterialType.Text = "";
            txtRawMaterialAmount.Clear();
            txtLength.Clear();
            txtWidth.Clear();
            lblResult.Text = "Результат";
            lblResult.ForeColor = Color.Black;
            lblResultDetails.Text = "";

            cmbProductType.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Валидация ввода чисел
        private void txtRawMaterialAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLength_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidateDecimalInput((TextBox)sender, e);
        }

        private void txtWidth_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidateDecimalInput((TextBox)sender, e);
        }

        private void ValidateDecimalInput(TextBox textBox, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            // Заменяем точку на запятую
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }

            // Проверяем, что запятая только одна
            if (e.KeyChar == ',' && textBox.Text.Contains(","))
            {
                e.Handled = true;
            }
        }
    }
}