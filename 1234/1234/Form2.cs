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
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.VisualBasic;

namespace _1234
{
    public partial class Form2 : Form
    {
        static public string SQL = "Data Source=M15-I3W302;Initial Catalog=Дневник эмоций;Integrated Security=True";
        private string userEmail;
        private bool isModerator;

        private Panel card;
        private Panel inputPanel;

        private TextBox txtDiary;
        private TrackBar trackEmotion;

        private Button btnSave;
        private Button btnExit;

        private RichTextBox richTextBox1;


        public Form2(string email, bool moderator)
        {
            InitializeComponent();

            userEmail = email;
            isModerator = moderator;

            //MessageBox.Show("MODERATOR = " + isModerator);

            CreateDesign();
            LoadNotes();
        }
        // ДИЗАЙН ФОРМЫ
        private void CreateDesign()
        {
            this.Text = "Дневник эмоций";
            this.Size = new Size(900, 760);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(255, 245, 245);

            // ===== CARD =====
            card = new Panel();
            card.Size = new Size(700, 650);
            card.Location = new Point(90, 20);
            card.BackColor = Color.White;
            this.Controls.Add(card);

            // ===== TITLE =====
            Label lblTitle = new Label();
            lblTitle.Text = "Дневник эмоций";
            lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(220, 10);
            card.Controls.Add(lblTitle);

            // ================= INPUT PANEL =================
            inputPanel = new Panel();
            inputPanel.Size = new Size(600, 280);
            inputPanel.Location = new Point(50, 60);
            inputPanel.BackColor = Color.Transparent;
            card.Controls.Add(inputPanel);

            // ===== LABEL =====
            Label lblDiaryHint = new Label();
            lblDiaryHint.Text = "Введите вашу запись:";
            lblDiaryHint.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDiaryHint.Location = new Point(0, 0);
            lblDiaryHint.AutoSize = true;
            inputPanel.Controls.Add(lblDiaryHint);

            // ===== TEXTBOX =====
            txtDiary = new TextBox();
            txtDiary.Multiline = true;
            txtDiary.Size = new Size(560, 110);
            txtDiary.Location = new Point(0, 25);
            txtDiary.Font = new Font("Segoe UI", 11);
            txtDiary.BackColor = Color.MistyRose;
            inputPanel.Controls.Add(txtDiary);

            // ===== TRACKBAR LABEL =====
            Label lblEmotion = new Label();
            lblEmotion.Text = "Уровень эмоции (0–10)";
            lblEmotion.Location = new Point(0, 145);
            lblEmotion.AutoSize = true;
            inputPanel.Controls.Add(lblEmotion);

            // ===== TRACKBAR =====
            trackEmotion = new TrackBar();
            trackEmotion.Location = new Point(0, 155);
            trackEmotion.Size = new Size(560, 45);
            trackEmotion.Minimum = 0;
            trackEmotion.Maximum = 10;
            trackEmotion.TickFrequency = 1;   // важно
            trackEmotion.SmallChange = 1;
            trackEmotion.LargeChange = 1;
            trackEmotion.TickStyle = TickStyle.BottomRight;
            inputPanel.Controls.Add(trackEmotion);

            // ===== VALUE LABEL (ИСПРАВЛЕНО) =====
            Label lblValue = new Label();
            lblValue.Text = "0";
            lblValue.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblValue.AutoSize = true;
            lblValue.Location = new Point(trackEmotion.Right + 10, trackEmotion.Top + 5);

            trackEmotion.Scroll += (s, e) =>
            {
                lblValue.Text = trackEmotion.Value.ToString();
                lblValue.Location = new Point(trackEmotion.Right + 10, trackEmotion.Top + 5);
            };

            inputPanel.Controls.Add(lblValue);

            // ===== SAVE BUTTON =====
            btnSave = new Button();
            btnSave.Text = "Сохранить";
            btnSave.Size = new Size(200, 40);
            btnSave.Location = new Point(180, trackEmotion.Bottom + 35);
            btnSave.BackColor = Color.FromArgb(230, 160, 145);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += btnSave_Click;
            inputPanel.Controls.Add(btnSave);

            // ===== EXIT =====
            btnExit = new Button();
            btnExit.Text = "Выход";
            btnExit.Size = new Size(90, 30);
            btnExit.Location = new Point(600, 15);
            btnExit.Click += btnExit_Click;
            card.Controls.Add(btnExit);

            // ================= ADMIN BUTTONS =================
            int topY = 200;   // ← ВАЖНО (было 10)
            int startX = 70;
            int size = 42;
            int gap = 10;

            Button MakeBtn(string text, int x, EventHandler click)
            {
                Button b = new Button();
                b.Text = text;
                b.Size = new Size(size, size);
                b.Location = new Point(x, topY);
                b.FlatStyle = FlatStyle.Flat;
                b.BackColor = Color.FromArgb(230, 160, 145);
                b.ForeColor = Color.White;
                b.Click += click;
                return b;
            }

            Button btnStats = MakeBtn("📊", startX + (size + gap) * 0, BtnStats_Click);
            Button btnWeek = MakeBtn("🧠", startX + (size + gap) * 1, BtnWeek_Click);
            Button btnFilter = MakeBtn("🏷", startX + (size + gap) * 2, BtnFilter_Click);
            Button btnDanger = MakeBtn("🚨", startX + (size + gap) * 3, BtnDanger_Click);

            card.Controls.Add(btnStats);
            card.Controls.Add(btnWeek);
            card.Controls.Add(btnFilter);
            card.Controls.Add(btnDanger);

            btnStats.Visible = isModerator;
            btnWeek.Visible = isModerator;
            btnFilter.Visible = isModerator;
            btnDanger.Visible = isModerator;

            // ===== HISTORY =====
            Label lblHistory = new Label();
            lblHistory.Text = "История";
            lblHistory.Location = new Point(70, inputPanel.Bottom + 20);
            lblHistory.AutoSize = true;
            card.Controls.Add(lblHistory);

            richTextBox1 = new RichTextBox();
            richTextBox1.Location = new Point(70, inputPanel.Bottom + 45);
            richTextBox1.Size = new Size(560, 250);
            richTextBox1.ReadOnly = true;
            card.Controls.Add(richTextBox1);

            // ===== HIDE INPUT FOR ADMIN =====
            if (isModerator)
            {
                inputPanel.Visible = false;
            }
        }

        // СОХРАНЕНИЕ
        private void btnSave_Click(object sender, EventArgs e)
        {
            string text = txtDiary.Text.Trim();

            if (text == "")
            {
                MessageBox.Show("Введите запись");
                return;
            }

            using (SqlConnection conn =
                   new SqlConnection(SQL))
            {
                string query =
                @"INSERT INTO Эмоции
                (
                    Почта,
                    ТекстЗаписи,
                    Эмоция,
                    Дата
                )
                VALUES
                (
                    @Почта,
                    @ТекстЗаписи,
                    @Эмоция,
                    @Дата
                )";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@Почта",
                    userEmail);

                cmd.Parameters.AddWithValue(
                    "@ТекстЗаписи",
                    text);

                cmd.Parameters.AddWithValue(
                    "@Эмоция",
                    trackEmotion.Value);

                cmd.Parameters.AddWithValue(
                    "@Дата",
                    DateTime.Now);

                conn.Open();

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Запись сохранена");
            int emotion = trackEmotion.Value;

            string message = "";
            string advice = "";

            switch (emotion)
            {
                case 0:
                    message = "Очень тяжёлое состояние 😢";
                    advice = "Важно не оставаться одному. Попробуй поговорить с близким человеком или просто отдохнуть.";
                    break;

                case 1:
                    message = "Очень плохо 💔";
                    advice = "Сейчас лучше снизить нагрузку и постараться переключиться на что-то спокойное.";
                    break;

                case 2:
                    message = "Плохое настроение 😔";
                    advice = "Попробуй тёплый чай, музыку или прогулку — это поможет немного стабилизироваться.";
                    break;

                case 3:
                    message = "Ниже среднего 😕";
                    advice = "Сфокусируйся на маленьких приятных вещах — они реально помогают.";
                    break;

                case 4:
                    message = "Слегка грустно 😐";
                    advice = "Можно попробовать сменить деятельность или немного отдохнуть от дел.";
                    break;

                case 5:
                    message = "Нейтральное состояние 🙂";
                    advice = "Хороший момент, чтобы заняться чем-то полезным или приятным.";
                    break;

                case 6:
                    message = "Немного лучше среднего 🙂";
                    advice = "Попробуй закрепить это состояние — музыка, хобби или общение помогут.";
                    break;

                case 7:
                    message = "Хорошее настроение 😊";
                    advice = "Отличный день — используй это состояние для продуктивных дел.";
                    break;

                case 8:
                    message = "Очень хорошее настроение 😄";
                    advice = "Супер! Поделись позитивом с другими или займись любимым делом.";
                    break;

                case 9:
                    message = "Отличное настроение 🔥";
                    advice = "Ты на подъёме! Сейчас идеальное время для активных действий.";
                    break;

                case 10:
                    message = "Максимальный позитив 😍";
                    advice = "Потрясающее состояние! Запомни этот момент и используй энергию по максимуму.";
                    break;
            }

            // выводим плашку
            MessageBox.Show(
                message + "\n\n" + advice,
                "Анализ эмоции",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            txtDiary.Clear();

            trackEmotion.Value = 0;

            LoadNotes();

        }

        // ЗАГРУЗКА
        private void LoadNotes()
        {
            using (SqlConnection conn =
                 new SqlConnection(SQL))
            {
                string query;

                if (isModerator)
                {
                    query =
                    @"SELECT
                        Id,
                        Почта,
                        ТекстЗаписи,
                        Эмоция,
                        Дата
                      FROM Эмоции
                      ORDER BY Дата DESC";
                }
                else
                {
                    query =
                    @"SELECT
                        Id,
                        Почта,
                        ТекстЗаписи,
                        Эмоция,
                        Дата
                      FROM Эмоции
                      WHERE Почта=@Почта
                      ORDER BY Дата DESC";
                }

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                if (!isModerator)
                {
                    cmd.Parameters.AddWithValue(
                        "@Почта",
                        userEmail);
                }

                conn.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                StringBuilder sb =
                    new StringBuilder();

                while (reader.Read())
                {
                    DateTime date =
        Convert.ToDateTime(reader["Дата"]);

                    sb.AppendLine(
                        "════════════════════════════════════");

                    sb.AppendLine(
                        "📝 Запись № " +
                        reader["Id"]);

                    sb.AppendLine(
                        "👤 Пользователь: " +
                        reader["Почта"]);

                    sb.AppendLine(
                        "📅 Дата: " +
                        date.ToString("dd.MM.yyyy HH:mm"));

                    sb.AppendLine(
                        "😊 Настроение: " +
                        reader["Эмоция"] + "/10");

                    sb.AppendLine("");

                    sb.AppendLine(
                        reader["ТекстЗаписи"].ToString());

                    sb.AppendLine("");

                    sb.AppendLine(
                        "════════════════════════════════════");

                    sb.AppendLine();
                }

                richTextBox1.Text =
                    sb.ToString();
            }
        }


        private void Form2_Load(object sender, EventArgs e)
        {

        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Form1 form =
                new Form1();

            form.Show();

            this.Close();
        }
        private void BtnStats_Click(object sender, EventArgs e)
        {
            Form chartForm = new Form();
            chartForm.Text = "График эмоций";
            chartForm.Size = new Size(800, 500);

            Chart chart = new Chart();
            chart.Dock = DockStyle.Fill;

            ChartArea area = new ChartArea();
            chart.ChartAreas.Add(area);

            Series series = new Series();
            series.ChartType = SeriesChartType.Column;

            using (SqlConnection conn = new SqlConnection(SQL))
            {
                conn.Open();

                string query = "SELECT Эмоция FROM Эмоции";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                int i = 1;

                while (reader.Read())
                {
                    int value = Convert.ToInt32(reader["Эмоция"]);
                    series.Points.AddXY(i, value);
                    i++;
                }
            }

            chart.Series.Add(series);
            chartForm.Controls.Add(chart);
            chartForm.Show();
        }
        private void BtnWeek_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(SQL))
            {
                conn.Open();

                string query = @"
        SELECT AVG(Эмоция)
        FROM Эмоции
        WHERE Дата >= DATEADD(DAY, -7, GETDATE())";

                SqlCommand cmd = new SqlCommand(query, conn);

                object result = cmd.ExecuteScalar();

                double avg = result == DBNull.Value ? 0 : Convert.ToDouble(result);

                string msg =
                    "📊 Среднее настроение за 7 дней: " +
                    avg.ToString("0.0") + "/10";

                MessageBox.Show(msg, "Аналитика недели");
            }
        }
        private void BtnFilter_Click(object sender, EventArgs e)
        {
            string type = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите: low / mid / high");

            string condition = "";

            if (type == "low") condition = "Эмоция BETWEEN 0 AND 3";
            if (type == "mid") condition = "Эмоция BETWEEN 4 AND 7";
            if (type == "high") condition = "Эмоция BETWEEN 8 AND 10";

            using (SqlConnection conn = new SqlConnection(SQL))
            {
                conn.Open();

                string query = "SELECT * FROM Эмоции WHERE " + condition;

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                StringBuilder sb = new StringBuilder();

                while (reader.Read())
                {
                    sb.AppendLine(reader["Почта"] + " | " +
                                  reader["Эмоция"] + " | " +
                                  reader["ТекстЗаписи"]);
                }

                MessageBox.Show(sb.ToString(), "Фильтр");
            }
        }
        private void BtnDanger_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(SQL))
            {
                conn.Open();

                string query =
                    "SELECT * FROM Эмоции WHERE Эмоция <= 3";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("⚠️ ПЛОХИЕ ЭМОЦИИ:\n");

                while (reader.Read())
                {
                    sb.AppendLine(
                        reader["Почта"] + " → " +
                        reader["Эмоция"] + "/10");
                }

                MessageBox.Show(sb.ToString(), "Тревога");
            }
        }
    }
}
