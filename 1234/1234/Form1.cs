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
using System.Text.RegularExpressions;


namespace _1234
{
    public partial class Form1 : Form
    {
        static public string SQL = "Data Source=M15-I3W302;Initial Catalog=Дневник эмоций;Integrated Security=True";
        private Panel card;

        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtConfirm;

        private Button btnRegister;
        private Button btnShowPassword;

        private Label lblLogin;


        public Form1()
        {
            InitializeComponent();
            DesignUI();
            
        }
        private void DesignUI()
        {
            this.Text = "Регистрация";

            this.Size = new Size(1000, 750);

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.BackColor =
                Color.FromArgb(245, 235, 230);

            card = new Panel();

            card.Size = new Size(520, 560);

            card.BackColor = Color.White;

            card.Location =
                new Point(230, 70);

            this.Controls.Add(card);

            Label title = new Label();

            title.Text = "Создать аккаунт";

            title.Font =
                new Font("Segoe UI", 22, FontStyle.Bold);

            title.AutoSize = true;

            title.Location =
                new Point(110, 30);

            card.Controls.Add(title);

            Label lblEmail = new Label();

            lblEmail.Text = "Почта";

            lblEmail.Font =
                new Font("Segoe UI", 11);

            lblEmail.Location =
                new Point(60, 100);

            card.Controls.Add(lblEmail);

            txtEmail =
                CreateTextBox(60, 130);

            card.Controls.Add(txtEmail);

            Label lblPassword = new Label();

            lblPassword.Text = "Пароль";

            lblPassword.Font =
                new Font("Segoe UI", 11);

            lblPassword.Location =
                new Point(60, 190);

            card.Controls.Add(lblPassword);

            txtPassword =
                CreateTextBox(60, 220);

            txtPassword.UseSystemPasswordChar = true;

            card.Controls.Add(txtPassword);

            btnShowPassword = new Button();

            btnShowPassword.Text = "👁";

            btnShowPassword.Size =
                new Size(45, 35);

            btnShowPassword.Location =
                new Point(420, 220);

            btnShowPassword.Click +=
                BtnShowPassword_Click;

            card.Controls.Add(btnShowPassword);

            Label lblConfirm = new Label();

            lblConfirm.Text =
                "Повторите пароль";

            lblConfirm.Font =
                new Font("Segoe UI", 11);

            lblConfirm.Location =
                new Point(60, 280);

            card.Controls.Add(lblConfirm);

            txtConfirm =
                CreateTextBox(60, 310);

            txtConfirm.UseSystemPasswordChar = true;

            card.Controls.Add(txtConfirm);

            btnRegister = new Button();

            btnRegister.Text =
                "Зарегистрироваться";

            btnRegister.Size =
                new Size(400, 50);

            btnRegister.Location =
                new Point(60, 400);

            btnRegister.FlatStyle =
                FlatStyle.Flat;

            btnRegister.FlatAppearance.BorderSize = 0;

            btnRegister.BackColor =
                Color.FromArgb(230, 160, 145);

            btnRegister.ForeColor =
                Color.White;

            btnRegister.Font =
                new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Bold);

            btnRegister.Click +=
                BtnRegister_Click;

            card.Controls.Add(btnRegister);

            lblLogin = new Label();

            lblLogin.Text =
                "Уже есть аккаунт? Войти";

            lblLogin.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Underline);

            lblLogin.ForeColor =
                Color.FromArgb(230, 160, 145);

            lblLogin.AutoSize = true;

            lblLogin.Cursor =
                Cursors.Hand;

            lblLogin.Location =
                new Point(155, 470);

            lblLogin.Click +=
                LblLogin_Click;

            card.Controls.Add(lblLogin);
        }

        private TextBox CreateTextBox(int x, int y)
        {
            TextBox txt = new TextBox();

            txt.Location =
                new Point(x, y);

            txt.Size =
                new Size(350, 35);

            txt.Font =
                new Font("Segoe UI", 12);

            return txt;
        }
        private void BtnShowPassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
               !txtPassword.UseSystemPasswordChar;

            txtConfirm.UseSystemPasswordChar =
                !txtConfirm.UseSystemPasswordChar;
        }

        // ПРОВЕРКА EMAIL
        private bool IsValidEmail(string email)
        {
            string pattern =
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(email, pattern);
        }

        // РЕГИСТРАЦИЯ
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string email =
                 txtEmail.Text.Trim();

            string password =
                txtPassword.Text;

            string confirm =
                txtConfirm.Text;

            if (email == "" ||
                password == "" ||
                confirm == "")
            {
                MessageBox.Show(
                    "Заполните все поля");

                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show(
                    "Введите корректную почту");

                return;
            }

            if (password != confirm)
            {
                MessageBox.Show(
                    "Пароли не совпадают");

                return;
            }

            using (SqlConnection conn =
                   new SqlConnection(SQL))
            {
                conn.Open();

                // Проверяем, существует ли уже пользователь
                string checkQuery =
                    @"SELECT COUNT(*)
                      FROM Пользователи
                      WHERE Почта=@Почта";

                using (SqlCommand checkCmd =
                       new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue(
                        "@Почта",
                        email);

                    int count =
                        (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show(
                            "Пользователь с такой почтой уже существует");

                        return;
                    }
                }

                // Регистрация
                string insertQuery =
                    @"INSERT INTO Пользователи
                      (
                          Почта,
                          Пароль
                      )
                      VALUES
                      (
                          @Почта,
                          @Пароль
                      )";

                using (SqlCommand cmd =
                       new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@Почта",
                        email);

                    cmd.Parameters.AddWithValue(
                        "@Пароль",
                        password);

                    try
                    {
                        cmd.ExecuteNonQuery();

                        MessageBox.Show(
                            "Регистрация выполнена");

                        // false = обычный пользователь
                        Form2 form2 =
                            new Form2(email, false);

                        form2.Show();

                        this.Hide();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ex.Message);
                    }
                }
            }
        }
        private void LblLogin_Click(object sender, EventArgs e)
        {
            Form3 form3 =
                new Form3();

            form3.Show();

            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
