using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class SuppliersForm : Form
    {
        private string connectionString = "Server=SEMERICH;Database=УП;Integrated Security=True;";
        private DataTable dataTable;

        public SuppliersForm()
        {
            InitializeComponent();
            LoadSuppliers();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.ResizeRedraw = true;
        }

        private void LoadSuppliers()
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            ID_Партнера as ID,
                            Тип,
                            Наименование_Компании as Название,
                            Юр_адрес as Адрес,
                            ИНН,
                            ФИО_директора as КонтактноеЛицо,
                            Телефон,
                            Почта as Email,
                            Рейтинг,
                            Места_продаж as МестаПродаж,
                            История_реализации_продукта as ИсторияРеализации
                        FROM Партнеры
                        ORDER BY ID_Партнера ASC";

                    using (var adapter = new SqlDataAdapter(query, conn))
                    {
                        dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dataGridView1.DataSource = dataTable;

                        // Сделаем ID только для чтения
                        if (dataGridView1.Columns["ID"] != null)
                            dataGridView1.Columns["ID"].ReadOnly = true;

                        // Убедимся, что ИНН есть и не пустой при сохранении
                        if (dataGridView1.Columns["ИНН"] != null)
                            dataGridView1.Columns["ИНН"].HeaderText = "ИНН";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void btnSave_Click1(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellInEditMode)
                dataGridView1.EndEdit();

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
                                    // Проверяем, что ИНН не пустой
                                    if (string.IsNullOrWhiteSpace(row["ИНН"]?.ToString()))
                                    {
                                        MessageBox.Show("Поле 'ИНН' обязательно для заполнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    using (var cmd = new SqlCommand(@"
                                        INSERT INTO Партнеры (
                                            Тип,
                                            Наименование_Компании,
                                            Юр_адрес,
                                            ИНН,
                                            ФИО_директора,
                                            Телефон,
                                            Почта,
                                            Рейтинг,
                                            Места_продаж,
                                            История_реализации_продукта
                                        )
                                        VALUES (
                                            @Тип,
                                            @Название,
                                            @Адрес,
                                            @ИНН,
                                            @КонтактноеЛицо,
                                            @Телефон,
                                            @Email,
                                            @Рейтинг,
                                            @МестаПродаж,
                                            @ИсторияРеализации
                                        );
                                        SELECT SCOPE_IDENTITY();", conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@Тип", row["Тип"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Название", row["Название"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Адрес", row["Адрес"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@ИНН", row["ИНН"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@КонтактноеЛицо", row["КонтактноеЛицо"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Телефон", row["Телефон"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Email", row["Email"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Рейтинг", row["Рейтинг"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDecimal(row["Рейтинг"]));
                                        cmd.Parameters.AddWithValue("@МестаПродаж", row["МестаПродаж"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@ИсторияРеализации", row["ИсторияРеализации"] ?? (object)DBNull.Value);

                                        int newId = Convert.ToInt32(cmd.ExecuteScalar());
                                        row["ID"] = newId;
                                    }
                                }
                                else if (row.RowState == DataRowState.Modified)
                                {
                                    // Проверяем ИНН при обновлении
                                    if (string.IsNullOrWhiteSpace(row["ИНН"]?.ToString()))
                                    {
                                        MessageBox.Show("Поле 'ИНН' обязательно для заполнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    using (var cmd = new SqlCommand(@"
                                        UPDATE Партнеры SET
                                            Тип = @Тип,
                                            Наименование_Компании = @Название,
                                            Юр_адрес = @Адрес,
                                            ИНН = @ИНН,
                                            ФИО_директора = @КонтактноеЛицо,
                                            Телефон = @Телефон,
                                            Почта = @Email,
                                            Рейтинг = @Рейтинг,
                                            Места_продаж = @МестаПродаж,
                                            История_реализации_продукта = @ИсторияРеализации
                                        WHERE ID_Партнера = @Id", conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@Id", row["ID"]);
                                        cmd.Parameters.AddWithValue("@Тип", row["Тип"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Название", row["Название"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Адрес", row["Адрес"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@ИНН", row["ИНН"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@КонтактноеЛицо", row["КонтактноеЛицо"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Телефон", row["Телефон"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Email", row["Email"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@Рейтинг", row["Рейтинг"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDecimal(row["Рейтинг"]));
                                        cmd.Parameters.AddWithValue("@МестаПродаж", row["МестаПродаж"] ?? (object)DBNull.Value);
                                        cmd.Parameters.AddWithValue("@ИсторияРеализации", row["ИсторияРеализации"] ?? (object)DBNull.Value);

                                        cmd.ExecuteNonQuery();
                                    }
                                }
                                else if (row.RowState == DataRowState.Deleted)
                                {
                                    int id = (int)row["ID", DataRowVersion.Original];
                                    using (var cmd = new SqlCommand("DELETE FROM Партнеры WHERE ID_Партнера = @Id", conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@Id", id);
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }

                            dataTable.AcceptChanges();
                        }

                        transaction.Commit();
                        MessageBox.Show("Сохранено успешно!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}