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
using Dapper;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Exam;
namespace Exam
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class User
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public int score1 { get; set; }
        }

        public static class DatabaseRepos
        {
            private static string con = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\USER\\source\\repos\\Exam\\Exam\\Database1.mdf;Integrated Security=True";
            public static void AddNewUser(User user)
            {
                using (var db = new SqlConnection(con))
                {
                    string query = "insert into users(username, password, score1) values(@Username, @Password, 0)";
                    db.Execute(query, user);
                }
            }
            public static User GetUser(string username, string password)
            {
                using (var db = new SqlConnection(con))
                {
                    string query = "SELECT * FROM users WHERE username = @Username AND password = @Password";
                    return db.QuerySingleOrDefault<User>(query, new { Username = username, Password = password });
                }
            }
            public static void UpdateScore(string username, int score)
            {
                using (var db = new SqlConnection(con))
                {
                    string query = "UPDATE Users SET score1 = score1 + @Score WHERE Username = @Username";
                    db.Execute(query, new { Score = score, Username = username });
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            bool isGuest = false;
            User user = DatabaseRepos.GetUser(textBox1.Text, textBox2.Text);
            if (user == null)
            {
                User newUser = new User() { Username = textBox1.Text, Password = textBox2.Text };
                DatabaseRepos.AddNewUser(newUser);
                MessageBox.Show("Аккаунт создан, нажмите снова кнопку Войти");
                return;
            }
            else
            {
                MessageBox.Show($"Добро пожаловать, {textBox1.Text}!");
                Form2 form2 = new Form2(isGuest, textBox1.Text);
                form2.Show();
                Hide();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Если вы не зарегистрируетесь, ваш прогресс не будет отображаться в таблице лидеров. Если вас это устраивает, вы можете войти как гость!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bool isGuest = true;
            MessageBox.Show("Вы вошли гостем, прогресс не будет отображаться");
            Form2 form2 = new Form2(isGuest, null);
            form2.Show();
            Hide();
        }
    }
}
