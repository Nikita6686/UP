using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace AttendanceSystem
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
            // Устанавливаем символ пароля
            txtPassword.UseSystemPasswordChar = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userRole = CheckCredentials(login, password);
            if (userRole != null)
            {
                // Успешная авторизация - передаем роль
                TableViewForm mainForm = new TableViewForm(userRole);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!",
                                "Ошибка авторизации",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                txtPassword.Text = "";
                txtLogin.Focus();
            }
        }

        private string CheckCredentials(string login, string password)
        {
            try
            {
                string connectionString = DatabaseHelper.ConnectionString;

                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Теперь получаем роль пользователя
                    string query = "SELECT Status FROM Users WHERE Login = ? AND Password = ?";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@p1", login);
                        command.Parameters.AddWithValue("@p2", password);

                        var result = command.ExecuteScalar();
                        return result?.ToString(); // Возвращаем роль (Admin/User) или null если не найден
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении запроса: {ex.Message}");
                return null;
            }
        }

        private void AuthForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}