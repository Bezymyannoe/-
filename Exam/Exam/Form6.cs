using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Exam.LoginWindow;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Exam
{
    public partial class Form6 : Form
    {
        private readonly string[] colors = { "Красный", "Синий", "Зелёный", "Жёлтый" };
        private readonly Color[] colorValues = { Color.Red, Color.Blue, Color.Green, Color.Yellow };
        private string username;
        private bool isGuest;
        private int score = 0;
        private int timeLeft = 30;
        private Random random = new Random();
        private int correctColorIndex;

        public Form6(bool isGuest, string username)
        {
            InitializeComponent();
            this.username = username;
            this.isGuest = isGuest;
        }
        private void GenerateQuestion()
        {
            int wordIndex = random.Next(colors.Length);
            correctColorIndex = random.Next(colors.Length);

            label1.Text = colors[wordIndex];
            label1.ForeColor = colorValues[correctColorIndex];
        }
        private void CheckAnswer(int selectedIndex)
        {
            if (selectedIndex == correctColorIndex)
            {
                score++;
                label2.Text = $"Очки: {score*10}";
            }
            GenerateQuestion();
        }
        private void StartGame()
        {
            score = 0;
            timeLeft = 30;
            timer1.Interval = 1000;
            timer1.Start();
            GenerateQuestion();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CheckAnswer(0);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CheckAnswer(1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CheckAnswer(2);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CheckAnswer(3);
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            StartGame();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            label3.Text = $"Оставшееся время: {timeLeft}";

            if (timeLeft == 0)
            {
                if (!isGuest)
                {
                    DatabaseRepos.UpdateScore(username, score * 10);
                    MessageBox.Show($"Игра завершена! Ваш результат: {score * 10} очков");
                    Menu form2 = new Menu(isGuest, username);
                    form2.Show();
                    Hide();
                }
                else
                {
                    MessageBox.Show($"Игра завершена! Ваш результат: {score * 10} очков");
                    Menu form2 = new Menu(isGuest, username);
                    form2.Show();
                    Hide();
                }

            }
        }
    }
}
