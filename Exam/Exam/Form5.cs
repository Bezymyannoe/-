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
    public partial class Form5 : Form
    {
        private Random random = new Random();
        private int click;              
        private string username;              
        private bool isGuest;                
        public Form5(bool isGuest, string username)
        {
            InitializeComponent();
            this.username = username;
            this.isGuest = isGuest;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            click++;

            int maxX = ClientSize.Width - button1.Width;
            int maxY = ClientSize.Height - button1.Height;

            int randomX = random.Next(0, maxX);
            int randomY = random.Next(0, maxY);

            button1.Location = new Point(randomX, randomY);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!isGuest)
            {
                DatabaseRepos.UpdateScore(username, click*10);
                MessageBox.Show($"Ваш результат {click*10} очков!");
            }
            Menu form2 = new Menu(isGuest, username);
            form2.Show();
            Hide();
        }
      
    }
}
