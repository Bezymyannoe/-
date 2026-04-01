using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dapper;
using Exam;
using static Exam.LoginWindow;

namespace Exam
{
    public partial class Form4 : Form
    {
        private string username;
        private bool isGuest;
        private int targetNumber;
        private int attempts;
        public Form4(bool isGuest, string username)
        {
            InitializeComponent();
            this.isGuest = isGuest;
            this.username = username;
            StartGame();
        }
        private void StartGame()
        {
            Random rand = new Random();
            targetNumber = rand.Next(1, 101); 
            attempts = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int guess;
            if (int.TryParse(textBox1.Text, out guess)) //проверка содержимого текст бокса
            {
                attempts++;
                label2.Text = $"Ушло попыток: {attempts}";
                if (guess == targetNumber)
                {
                    MessageBox.Show($"Поздравляем! Вы угадали число за {attempts} попыток");
                    if (!isGuest)
                    {
                        DatabaseRepos.UpdateScore(username, 100 - attempts); // Чем меньше попыток, тем больше очков
                    }
                    Menu form2 = new Menu(isGuest, username);
                    form2.Show();
                    Hide();
                }
                else if (guess < targetNumber)
                {
                    label1.Text = "Загаданное число больше";
                }
                else
                {
                    label1.Text = "Загаданное число меньше";
                }
            }
            else
            {
                MessageBox.Show("Введите корректное число!", "Ошибка");
            }
        }
    }

}
