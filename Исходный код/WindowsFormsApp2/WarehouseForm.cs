using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using WindowsFormsApp2;

namespace WindowsFormsApp2
{
    public partial class WarehouseForm : Form
    {
        private string connectionString = "Server=SEMERICH;Database=УП;Integrated Security=True;";
        private SqlDataAdapter adapter;
        private DataTable dataTable;

        public WarehouseForm()
        {
            InitializeComponent();
            LoadWarehouseData();
        }

        private void LoadWarehouseData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Тип,
                            ID_Материала,
                            Наименование,
                            Единица_измерения,
                            Количество,
                            Дата_обновления,
                            Цена,
                            Описание
                        FROM Склад";

                    adapter = new SqlDataAdapter(query, conn);
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                    dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // НЕ устанавливаем первичный ключ — пусть SqlCommandBuilder сам разберётся
                    dataGridViewMaterials.DataSource = dataTable;
                    dataGridViewMaterials.AllowUserToAddRows = true;
                    dataGridViewMaterials.ReadOnly = false;

                    // Убираем ID_Записи из DataGridView — он не нужен
                    // Если он случайно появился — удаляем
                    if (dataGridViewMaterials.Columns.Contains("ID_Записи"))
                    {
                        dataGridViewMaterials.Columns.Remove("ID_Записи");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных со склада: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dataGridViewMaterials.IsCurrentCellInEditMode)
                dataGridViewMaterials.EndEdit();

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        var changes = dataTable.GetChanges();
                        if (changes != null)
                        {
                            foreach (DataRow row in changes.Rows)
                            {
                                if (row.RowState == DataRowState.Added)
                                {
                                    // Проверяем обязательные поля для склада
                                    if (string.IsNullOrWhiteSpace(row["Наименование"]?.ToString()))
                                    {
                                        MessageBox.Show("Поле 'Наименование' обязательно для заполнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    using (var cmd = new SqlCommand(@"
                                INSERT INTO Склад (
                                    Тип,
                                    ID_Материала,
                                    Наименование,
                                    Единица_измерения,
                                    Количество,
                                    Дата_обновления,
                                    Цена,
                                    Описание
                                )
                                VALUES (
                                    @Тип,
                                    @ID_Материала,
                                    @Наименование,
                                    @Единица_измерения,
                                    @Количество,
                                    @Дата_обновления,
                                    @Цена,
                                    @Описание
                                );
                                SELECT SCOPE_IDENTITY();", conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@Тип", row["Тип"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@ID_Материала", row["ID_Материала"] == DBNull.Value ? (object)DBNull.Value : Convert.ToInt32(row["ID_Материала"]));
                                        cmd.Parameters.AddWithValue("@Наименование", row["Наименование"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Единица_измерения", row["Единица_измерения"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Количество", row["Количество"] == DBNull.Value ? (object)DBNull.Value : Convert.ToInt32(row["Количество"]));

                                        // Устанавливаем текущую дату для новых записей
                                        if (row["Дата_обновления"] == DBNull.Value || Convert.ToDateTime(row["Дата_обновления"]) == DateTime.MinValue)
                                        {
                                            row["Дата_обновления"] = DateTime.Now;
                                        }
                                        cmd.Parameters.AddWithValue("@Дата_обновления", row["Дата_обновления"]);

                                        cmd.Parameters.AddWithValue("@Цена", row["Цена"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDecimal(row["Цена"]));
                                        cmd.Parameters.AddWithValue("@Описание", row["Описание"] ?? (object)DBNull.Value);

                                        int newId = Convert.ToInt32(cmd.ExecuteScalar());
                                        row["ID_Записи"] = newId;
                                    }
                                }
                                else if (row.RowState == DataRowState.Modified)
                                {
                                    // Проверяем обязательные поля для склада
                                    if (string.IsNullOrWhiteSpace(row["Наименование"]?.ToString()))
                                    {
                                        MessageBox.Show("Поле 'Наименование' обязательно для заполнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    using (var cmd = new SqlCommand(@"
                                UPDATE Склад SET
                                    Тип = @Тип,
                                    ID_Материала = @ID_Материала,
                                    Наименование = @Наименование,
                                    Единица_измерения = @Единица_измерения,
                                    Количество = @Количество,
                                    Дата_обновления = @Дата_обновления,
                                    Цена = @Цена,
                                    Описание = @Описание
                                WHERE ID_Записи = @Id", conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@Id", row["ID_Записи"]);
                                        cmd.Parameters.AddWithValue("@Тип", row["Тип"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@ID_Материала", row["ID_Материала"] == DBNull.Value ? (object)DBNull.Value : Convert.ToInt32(row["ID_Материала"]));
                                        cmd.Parameters.AddWithValue("@Наименование", row["Наименование"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Единица_измерения", row["Единица_измерения"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Количество", row["Количество"] == DBNull.Value ? (object)DBNull.Value : Convert.ToInt32(row["Количество"]));

                                        // Обновляем дату обновления
                                        row["Дата_обновления"] = DateTime.Now;
                                        cmd.Parameters.AddWithValue("@Дата_обновления", row["Дата_обновления"]);

                                        cmd.Parameters.AddWithValue("@Цена", row["Цена"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDecimal(row["Цена"]));
                                        cmd.Parameters.AddWithValue("@Описание", row["Описание"] ?? (object)DBNull.Value);

                                        cmd.ExecuteNonQuery();
                                    }
                                }
                                else if (row.RowState == DataRowState.Deleted)
                                {
                                    int id = (int)row["ID_Записи", DataRowVersion.Original];
                                    using (var cmd = new SqlCommand("DELETE FROM Склад WHERE ID_Записи = @Id", conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@Id", id);
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }

                            dataTable.AcceptChanges();
                        }

                        transaction.Commit();
                        MessageBox.Show("Данные склада сохранены успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Ошибка базы данных: {sqlEx.Message}\n\nНомер ошибки: {sqlEx.Number}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException formatEx)
            {
                MessageBox.Show($"Ошибка формата данных: {formatEx.Message}\n\nПроверьте правильность ввода числовых полей (ID_Материала, Количество, Цена)", "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\nДетали: {ex.InnerException?.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewMaterials.SelectedRows.Count > 0)
                {
                    var result = MessageBox.Show("Вы уверены, что хотите удалить выбранные строки?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        foreach (DataGridViewRow row in dataGridViewMaterials.SelectedRows)
                        {
                            if (!row.IsNewRow)
                            {
                                var dataRowView = row.DataBoundItem as DataRowView;
                                if (dataRowView != null)
                                {
                                    dataRowView.Row.Delete();
                                }
                            }
                        }

                        adapter.Update(dataTable);
                        dataTable.AcceptChanges();
                        MessageBox.Show("Выбранные строки удалены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите строки для удаления.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WarehouseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (dataGridViewMaterials.IsCurrentCellInEditMode)
                    dataGridViewMaterials.EndEdit();

                adapter.Update(dataTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm adminForm = new MainForm();
            adminForm.Show();
        }
    }
}