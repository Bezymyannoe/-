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
using static Exam.Form1;
using Dapper;

namespace Exam
{

    public partial class Form2 : Form
    {
        private bool isGuest;
        private string username;

        public Form2(bool isGuest, string username)
        {
            InitializeComponent();
            this.isGuest = isGuest;
            this.username = username;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = this.username;
            bool isGuest = false;
            Form3 form3 = new Form3(isGuest, username);
            form3.Show();
            Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Тут всё просто. Кликайте на кнопку, зарабатывайте очки и поднимайтесь по списку лидеров!");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string con = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\USER\\source\\repos\\Exam\\Exam\\Database1.mdf;Integrated Security=True";
            string query = "SELECT username, score1 FROM users ORDER BY score1 DESC";

            using (var db = new SqlConnection(con))
            {
                var leaderBoard = db.Query<User>(query).ToList();
                StringBuilder sb = new StringBuilder();
                foreach (var user in leaderBoard)
                {
                    sb.AppendLine($"{user.Username}: {user.score1} очков");
                }
                MessageBox.Show(sb.ToString(), "Таблица лидеров");
            }
        }
         private void button7_Click(object sender, EventArgs e)
         {
            MessageBox.Show("Угадайте случайно выбранное число от 1 до 100. Если число будет названо неверно, вы узнаете, больше оно, или меньше загаданного числа. Чем меньше попыток потратите, тем больше очков получите!");
         }
        
        private void button6_Click(object sender, EventArgs e)
        {
            string username = this.username;
            bool isGuest = false;
            Form4 form4 = new Form4(isGuest, username);
            form4.Show();
            Hide();
        }
        
        private void button4_Click(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
            {
                form.Hide();
                form.Dispose();
                form.Close();
            }

            Environment.Exit(0); // Принудительное завершение приложения
        }

        private void button8_Click(object sender, EventArgs e)
        {
            MessageBox.Show("После каждого нажатия кнопка будет убегать от вас. Успейте её поймать и получайте очки!");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string username = this.username;
            bool isGuest = false;
            Form5 form5 = new Form5(isGuest, username);
            form5.Show();
            Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Классические камень-ножницы-бумага. Побеждайте и зарабатывайте очки!");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string username = this.username;
            bool isGuest = false;
            Form7 form7 = new Form7(isGuest, username);
            form7.Show();
            Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            MessageBox.Show("На экране показывается текст, означающий название цвета, но написанный другим цветом. Выбирайте правильный ответ по цвету текста и получайте очки, но торопитесь, у вас 15 секунд!");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string username = this.username;
            bool isGuest = false;
            Form6 form6 = new Form6(isGuest, username);
            form6.Show();
            Hide();
        }
    }
}
