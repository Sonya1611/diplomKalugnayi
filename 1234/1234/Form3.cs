using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1234
{
    public partial class Form3 : Form
    {
        static public string SQL = "Data Source=M15-I3W302;Initial Catalog=Дневник эмоций;Integrated Security=True";
        Panel card;

        TextBox txtEmail;
        TextBox txtPassword;

        Button btnLogin;
        Button btnShowPassword;
        public Form3()
        {
            InitializeComponent();
            DesignUI();
        }
        private void DesignUI()
        {
            // ФОРМА
            this.Text = "Авторизация";
            this.Size = new Size(1000, 700);

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.BackColor =
                Color.FromArgb(245, 235, 230);

            // КАРТОЧКА
            card = new Panel();

            card.Size = new Size(520, 430);

            card.BackColor = Color.White;

            card.Location = new Point(230, 110);

            this.Controls.Add(card);

            // ЗАГОЛОВОК
            Label title = new Label();

            title.Text = "Вход в аккаунт";

            title.Font =
                new Font("Segoe UI", 22, FontStyle.Bold);

            title.AutoSize = true;

            title.Location = new Point(120, 40);

            card.Controls.Add(title);

            // EMAIL
            Label lblEmail = new Label();

            lblEmail.Text = "Почта";

            lblEmail.Font =
                new Font("Segoe UI", 11);

            lblEmail.Location = new Point(60, 120);

            card.Controls.Add(lblEmail);

            txtEmail = CreateTextBox(60, 150);

            card.Controls.Add(txtEmail);

            // PASSWORD
            Label lblPassword = new Label();

            lblPassword.Text = "Пароль";

            lblPassword.Font =
                new Font("Segoe UI", 11);

            lblPassword.Location = new Point(60, 220);

            card.Controls.Add(lblPassword);

            txtPassword = CreateTextBox(60, 250);

            txtPassword.UseSystemPasswordChar = true;

            card.Controls.Add(txtPassword);

            // ПОКАЗАТЬ ПАРОЛЬ
            btnShowPassword = new Button();

            btnShowPassword.Text = "👁";

            btnShowPassword.Size = new Size(45, 35);

            btnShowPassword.Location =
                new Point(420, 250);

            btnShowPassword.Click +=
                BtnShowPassword_Click;

            card.Controls.Add(btnShowPassword);

            // КНОПКА ВОЙТИ
            btnLogin = new Button();

            btnLogin.Text = "Войти";

            btnLogin.Size = new Size(400, 50);

            btnLogin.Location = new Point(60, 330);

            btnLogin.FlatStyle = FlatStyle.Flat;

            btnLogin.FlatAppearance.BorderSize = 0;

            btnLogin.BackColor =
                Color.FromArgb(230, 160, 145);

            btnLogin.ForeColor = Color.White;

            btnLogin.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            btnLogin.Cursor = Cursors.Hand;

            btnLogin.Click += BtnLogin_Click;

            card.Controls.Add(btnLogin);
        }

        private TextBox CreateTextBox(int x, int y)
        {
            TextBox txt = new TextBox();

            txt.Location = new Point(x, y);

            txt.Size = new Size(350, 35);

            txt.Font =
                new Font("Segoe UI", 12);

            return txt;
        }

        // ПОКАЗАТЬ ПАРОЛЬ
        private void BtnShowPassword_Click(
            object sender,
            EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !txtPassword.UseSystemPasswordChar;
        }

        // АВТОРИЗАЦИЯ
        private void BtnLogin_Click(object sender,EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (email == "")
            {
                MessageBox.Show("Введите почту");
                return;
            }

            if (password == "")
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            using (SqlConnection conn = new SqlConnection(SQL))
            {
                conn.Open();

                string query =
                @"SELECT Роль
          FROM Пользователи
          WHERE Почта=@Почта
          AND Пароль=@Пароль";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Почта", email);
                cmd.Parameters.AddWithValue("@Пароль", password);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string role = reader["Роль"].ToString();

                    // ❗ только модератор = доступ к функциям
                    bool isModerator = string.Equals(role?.Trim(),"Модератор",StringComparison.OrdinalIgnoreCase);

                    //MessageBox.Show("Вход выполнен. Роль: " + role);

                    Form2 form2 = new Form2(email, isModerator);
                    form2.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверная почта или пароль");
                }
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
