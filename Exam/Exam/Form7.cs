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
    public partial class Form7 : Form
    {
        private string username; 
        private bool isGuest;     
        private int userScore = 0;   
        private int computerScore = 0; 
        public Form7(bool isGuest, string username)
        {
            InitializeComponent();
            this.username = username;
            this.isGuest = isGuest;
        }
        private void Play(string userChoice)
        {
            string[] options = { "Камень", "Ножницы", "Бумага" };
            string computerChoice = options[new Random().Next(0, options.Length)];

            pictureBox2.Visible = false;
            pictureBox1.Visible = false;
            pictureBox3.Visible = false;

            switch (computerChoice)
            {
                case "Камень": 
                    pictureBox2.Visible = true;
                    break;
                case "Бумага": 
                    pictureBox1.Visible = true;
                    break;
                case "Ножницы": 
                    pictureBox3.Visible = true;
                    break;
            }

            if (userChoice == computerChoice)
            {
                label3.Text = $"Ваших побед: {userScore}    I     Побед компьютера: {computerScore}";
                MessageBox.Show($"Ничья! Компьютер тоже выбрал {computerChoice}");
            }
            else if ((userChoice == "Камень" && computerChoice == "Ножницы") ||
                     (userChoice == "Ножницы" && computerChoice == "Бумага") ||
                     (userChoice == "Бумага" && computerChoice == "Камень"))
            {
                userScore++;
                label3.Text = $"Ваших побед: {userScore}    I     Побед компьютера: {computerScore}";
                MessageBox.Show($"Вы победили! Компьютер выбрал {computerChoice}");
            }
            else
            {
                computerScore++;
                label3.Text = $"Ваших побед: {userScore}    I     Побед компьютера: {computerScore}";
                MessageBox.Show($"Вы проиграли. Компьютер выбрал {computerChoice}");
            }

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Play("Камень");
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Play("Ножницы");
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Play("Бумага");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!isGuest)
            {
                DatabaseRepos.UpdateScore(username, userScore*10); 
                MessageBox.Show($"Игра завершена! Ваш результат: {userScore*10} очков");
            }
            else
            {
                MessageBox.Show($"Игра завершена! Ваш результат: {userScore*10} очков");
            }
            Menu form2 = new Menu(isGuest, username);
            form2.Show();
            Hide();
        }
    }
}
