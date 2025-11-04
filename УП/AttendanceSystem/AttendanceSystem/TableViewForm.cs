using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace AttendanceSystem
{
    public partial class TableViewForm : Form
    {
        private string currentTableName = "";
        private string userRole;

        public TableViewForm(string role)
        {
            InitializeComponent();
            userRole = role;
            SetupUserInterface();
        }

        private void SetupUserInterface()
        {
            // Настраиваем интерфейс в зависимости от роли
            if (userRole == "User")
            {
                // Пользователь не может редактировать
                dataGridViewTable.ReadOnly = true;
                SaveTable.Enabled = false;

                // Скрываем кнопку Users
                btnUsers.Visible = false;
            }
            else // Admin
            {
                dataGridViewTable.ReadOnly = false;
                SaveTable.Enabled = true;
                btnUsers.Visible = true;
            }
        }

        private void TableViewForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Учет посещаемости - {userRole}";
        }

        // Обработчики для кнопок таблиц
        private void btnEmployees_Click(object sender, EventArgs e)
        {
            ShowTable("Employees");
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            ShowTable("Attendance");
        }

        private void btnDepartments_Click(object sender, EventArgs e)
        {
            ShowTable("Departments");
        }

        private void btnSpecialties_Click(object sender, EventArgs e)
        {
            ShowTable("Specialties");
        }

        // Новая кнопка для таблицы Users (только для админа)
        private void btnUsers_Click(object sender, EventArgs e)
        {
            ShowTable("Users");
        }

        private void ShowTable(string tableName)
        {
            try
            {
                // Проверка доступа для пользователя
                if (userRole == "User" && tableName == "Users")
                {
                    MessageBox.Show("Доступ к таблице пользователей запрещен!", "Ошибка доступа",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                currentTableName = tableName;
                string connectionString = DatabaseHelper.ConnectionString;
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = $"SELECT * FROM {tableName}";
                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection))
                    {
                        System.Data.DataTable dt = new System.Data.DataTable();
                        adapter.Fill(dt);
                        dataGridViewTable.DataSource = dt;
                    }
                }

                // Обновляем заголовок формы
                this.Text = $"Учет посещаемости - {tableName} - {userRole}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении данных: {ex.Message}");
            }
        }

        // Кнопка Закрыть
        private void CloseTable_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Кнопка Сохранить
        private void SaveTable_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(currentTableName))
                {
                    MessageBox.Show("Сначала выберите таблицу для сохранения.");
                    return;
                }

                // Проверка прав для пользователя
                if (userRole == "User")
                {
                    MessageBox.Show("У вас нет прав для сохранения изменений!", "Ошибка прав",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string connectionString = DatabaseHelper.ConnectionString;
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    string query = $"SELECT * FROM {currentTableName}";
                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection))
                    {
                        using (OleDbCommandBuilder builder = new OleDbCommandBuilder(adapter))
                        {
                            adapter.Update((System.Data.DataTable)dataGridViewTable.DataSource);
                            MessageBox.Show("Изменения сохранены успешно!", "Сохранение",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}