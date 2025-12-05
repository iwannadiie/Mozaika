using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class MaterialsForm : Form
    {
        private string connectionString = "Server=SEMERICH;Database=УП;Integrated Security=True;";
        private DataTable dataTable = new DataTable();
        private SqlDataAdapter adapter = new SqlDataAdapter();
        private SqlConnection connection = new SqlConnection();

        public MaterialsForm()
        {
            InitializeComponent();
            InitializeDatabaseConnection();
            SetupDataGridViewColumns();
            LoadMaterials();
        }

        private void InitializeDatabaseConnection()
        {
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridViewColumns()
        {
            // Настраиваем DataGridView
            dataGridViewMaterials.AllowUserToAddRows = true;
            dataGridViewMaterials.AllowUserToDeleteRows = true;
            dataGridViewMaterials.ReadOnly = false;
            dataGridViewMaterials.EditMode = DataGridViewEditMode.EditOnEnter;
            dataGridViewMaterials.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Очищаем существующие колонки
            dataGridViewMaterials.Columns.Clear();

            // Добавляем колонки
            dataGridViewMaterials.Columns.Add("ID_Материала", "ID");
            dataGridViewMaterials.Columns.Add("Наименование", "Наименование");
            dataGridViewMaterials.Columns.Add("Тип", "Тип");
            dataGridViewMaterials.Columns.Add("Описание", "Описание");
            dataGridViewMaterials.Columns.Add("Количество_в_упаковке", "Кол-во в упак.");
            dataGridViewMaterials.Columns.Add("Единица_измерения", "Ед. изм.");
            dataGridViewMaterials.Columns.Add("Стоимость", "Цена");
            dataGridViewMaterials.Columns.Add("Текущий_остаток", "Текущий остаток");
            dataGridViewMaterials.Columns.Add("Минимальный_запас", "Мин. запас");

            // Настраиваем ширину колонок
            dataGridViewMaterials.Columns["ID_Материала"].Width = 50;
            dataGridViewMaterials.Columns["ID_Материала"].ReadOnly = true; // ID только для чтения
            dataGridViewMaterials.Columns["Наименование"].Width = 150;
            dataGridViewMaterials.Columns["Тип"].Width = 100;
            dataGridViewMaterials.Columns["Описание"].Width = 200;
            dataGridViewMaterials.Columns["Количество_в_упаковке"].Width = 100;
            dataGridViewMaterials.Columns["Единица_измерения"].Width = 70;
            dataGridViewMaterials.Columns["Стоимость"].Width = 80;
            dataGridViewMaterials.Columns["Текущий_остаток"].Width = 100;
            dataGridViewMaterials.Columns["Минимальный_запас"].Width = 100;
        }

        private void LoadMaterials()
        {
            try
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                string query = @"
                    SELECT 
                        ID_Материала,
                        Наименование,
                        Тип,
                        Описание,
                        Количество_в_упаковке,
                        Единица_измерения,
                        Стоимость,
                        Текущий_остаток,
                        Минимальный_запас
                    FROM Материалы
                    ORDER BY ID_Материала";

                adapter = new SqlDataAdapter(query, connection);

                // Создаем команды для операций с БД
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);
                adapter.InsertCommand = commandBuilder.GetInsertCommand();
                adapter.UpdateCommand = commandBuilder.GetUpdateCommand();
                adapter.DeleteCommand = commandBuilder.GetDeleteCommand();

                dataTable = new DataTable();
                adapter.Fill(dataTable);

                // Очищаем строки DataGridView
                dataGridViewMaterials.Rows.Clear();

                // Заполняем DataGridView данными
                foreach (DataRow row in dataTable.Rows)
                {
                    dataGridViewMaterials.Rows.Add(
                        row["ID_Материала"],
                        row["Наименование"],
                        row["Тип"],
                        row["Описание"],
                        row["Количество_в_упаковке"],
                        row["Единица_измерения"],
                        row["Стоимость"],
                        row["Текущий_остаток"],
                        row["Минимальный_запас"]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewMaterials.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Удалить выбранный материал?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        int materialId = 0;
                        if (dataGridViewMaterials.SelectedRows[0].Cells["ID_Материала"].Value != null &&
                            int.TryParse(dataGridViewMaterials.SelectedRows[0].Cells["ID_Материала"].Value.ToString(), out materialId) &&
                            materialId > 0)
                        {
                            // Удаляем из базы данных
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                string query = "DELETE FROM Материалы WHERE ID_Материала = @Id";
                                using (SqlCommand cmd = new SqlCommand(query, conn))
                                {
                                    cmd.Parameters.AddWithValue("@Id", materialId);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // Удаляем строку из DataGridView
                        dataGridViewMaterials.Rows.RemoveAt(dataGridViewMaterials.SelectedRows[0].Index);

                        MessageBox.Show("Материал удален", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        LoadMaterials(); // Перезагружаем данные в случае ошибки
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите материал для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridViewMaterials_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && !dataGridViewMaterials.Rows[e.RowIndex].IsNewRow)
                {
                    // Получаем значения из строки
                    DataGridViewRow row = dataGridViewMaterials.Rows[e.RowIndex];

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        // Проверяем, существует ли уже запись
                        int materialId = 0;
                        if (row.Cells["ID_Материала"].Value != null)
                        {
                            int.TryParse(row.Cells["ID_Материала"].Value.ToString(), out materialId);
                        }

                        SqlCommand cmd;

                        if (materialId > 0)
                        {
                            // Обновление существующей записи
                            cmd = new SqlCommand(@"
                                UPDATE Материалы 
                                SET Наименование = @Name,
                                    Тип = @Type,
                                    Описание = @Description,
                                    Количество_в_упаковке = @PackageQty,
                                    Единица_измерения = @Unit,
                                    Стоимость = @Price,
                                    Текущий_остаток = @CurrentStock,
                                    Минимальный_запас = @MinStock
                                WHERE ID_Материала = @Id", conn);
                            cmd.Parameters.AddWithValue("@Id", materialId);
                        }
                        else
                        {
                            // Добавление новой записи
                            cmd = new SqlCommand(@"
                                INSERT INTO Материалы 
                                (Наименование, Тип, Описание, 
                                 Количество_в_упаковке, Единица_измерения, Стоимость,
                                 Текущий_остаток, Минимальный_запас, ID_Поставщика)
                                VALUES (@Name, @Type, @Description, 
                                        @PackageQty, @Unit, @Price, 
                                        @CurrentStock, @MinStock, 1)", conn); // ID_Поставщика = 1 по умолчанию
                        }

                        // Добавляем параметры
                        cmd.Parameters.AddWithValue("@Name", row.Cells["Наименование"].Value?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@Type", row.Cells["Тип"].Value?.ToString() ?? "Глина");
                        cmd.Parameters.AddWithValue("@Description", row.Cells["Описание"].Value?.ToString() ?? "");

                        // Числовые параметры
                        decimal packageQty = 0, price = 0, currentStock = 0, minStock = 0;
                        decimal.TryParse(row.Cells["Количество_в_упаковке"].Value?.ToString(), out packageQty);
                        decimal.TryParse(row.Cells["Стоимость"].Value?.ToString(), out price);
                        decimal.TryParse(row.Cells["Текущий_остаток"].Value?.ToString(), out currentStock);
                        decimal.TryParse(row.Cells["Минимальный_запас"].Value?.ToString(), out minStock);

                        cmd.Parameters.AddWithValue("@PackageQty", packageQty);
                        cmd.Parameters.AddWithValue("@Unit", row.Cells["Единица_измерения"].Value?.ToString() ?? "кг");
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@CurrentStock", currentStock);
                        cmd.Parameters.AddWithValue("@MinStock", minStock);

                        cmd.ExecuteNonQuery();

                        // Если это была новая запись, обновляем ID
                        if (materialId == 0)
                        {
                            LoadMaterials(); // Перезагружаем для получения нового ID
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MaterialsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Сохраняем все несохраненные изменения перед закрытием
                if (dataGridViewMaterials.IsCurrentCellDirty)
                {
                    dataGridViewMaterials.EndEdit();
                }

                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewMaterials_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show($"Ошибка в данных: {e.Exception.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            e.ThrowException = false;
        }
    }
}