namespace Exam
{
    partial class Menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.clicker_button = new System.Windows.Forms.Button();
            this.rules_button1 = new System.Windows.Forms.Button();
            this.leaderboard_button = new System.Windows.Forms.Button();
            this.game2_button = new System.Windows.Forms.Button();
            this.rules_button2 = new System.Windows.Forms.Button();
            this.menu_label = new System.Windows.Forms.Label();
            this.quit_button = new System.Windows.Forms.Button();
            this.game3_button = new System.Windows.Forms.Button();
            this.rules_button3 = new System.Windows.Forms.Button();
            this.rps_button = new System.Windows.Forms.Button();
            this.rules_button5 = new System.Windows.Forms.Button();
            this.game4_button = new System.Windows.Forms.Button();
            this.rules_button4 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // clicker_button
            // 
            this.clicker_button.Location = new System.Drawing.Point(104, 70);
            this.clicker_button.Name = "clicker_button";
            this.clicker_button.Size = new System.Drawing.Size(112, 43);
            this.clicker_button.TabIndex = 0;
            this.clicker_button.Text = "Кликкер";
            this.clicker_button.UseVisualStyleBackColor = true;
            this.clicker_button.Click += new System.EventHandler(this.Click_Clicker);
            // 
            // rules_button1
            // 
            this.rules_button1.Location = new System.Drawing.Point(222, 70);
            this.rules_button1.Name = "rules_button1";
            this.rules_button1.Size = new System.Drawing.Size(112, 43);
            this.rules_button1.TabIndex = 2;
            this.rules_button1.Text = "Правила";
            this.rules_button1.UseVisualStyleBackColor = true;
            this.rules_button1.Click += new System.EventHandler(this.Click_Rules1);
            // 
            // leaderboard_button
            // 
            this.leaderboard_button.Location = new System.Drawing.Point(622, 393);
            this.leaderboard_button.Name = "leaderboard_button";
            this.leaderboard_button.Size = new System.Drawing.Size(155, 45);
            this.leaderboard_button.TabIndex = 5;
            this.leaderboard_button.Text = "Таблица лидеров";
            this.leaderboard_button.UseVisualStyleBackColor = true;
            this.leaderboard_button.Click += new System.EventHandler(this.Click_ShowLeaderboard);
            // 
            // game2_button
            // 
            this.game2_button.Location = new System.Drawing.Point(104, 119);
            this.game2_button.Name = "game2_button";
            this.game2_button.Size = new System.Drawing.Size(112, 43);
            this.game2_button.TabIndex = 7;
            this.game2_button.Text = "Угадай число";
            this.game2_button.UseVisualStyleBackColor = true;
            this.game2_button.Click += new System.EventHandler(this.Click_Game2);
            // 
            // rules_button2
            // 
            this.rules_button2.Location = new System.Drawing.Point(222, 119);
            this.rules_button2.Name = "rules_button2";
            this.rules_button2.Size = new System.Drawing.Size(112, 43);
            this.rules_button2.TabIndex = 8;
            this.rules_button2.Text = "Правила";
            this.rules_button2.UseVisualStyleBackColor = true;
            this.rules_button2.Click += new System.EventHandler(this.Click_Rules2);
            // 
            // menu_label
            // 
            this.menu_label.AutoSize = true;
            this.menu_label.Location = new System.Drawing.Point(101, 54);
            this.menu_label.Name = "menu_label";
            this.menu_label.Size = new System.Drawing.Size(85, 13);
            this.menu_label.TabIndex = 9;
            this.menu_label.Text = "Выберите игру!";
            // 
            // quit_button
            // 
            this.quit_button.Location = new System.Drawing.Point(713, 12);
            this.quit_button.Name = "quit_button";
            this.quit_button.Size = new System.Drawing.Size(75, 23);
            this.quit_button.TabIndex = 10;
            this.quit_button.Text = "Выход";
            this.quit_button.UseVisualStyleBackColor = true;
            this.quit_button.Click += new System.EventHandler(this.Click_Quit);
            // 
            // game3_button
            // 
            this.game3_button.Location = new System.Drawing.Point(104, 168);
            this.game3_button.Name = "game3_button";
            this.game3_button.Size = new System.Drawing.Size(112, 43);
            this.game3_button.TabIndex = 11;
            this.game3_button.Text = "Поймай кнопку";
            this.game3_button.UseVisualStyleBackColor = true;
            this.game3_button.Click += new System.EventHandler(this.Click_Game3);
            // 
            // rules_button3
            // 
            this.rules_button3.Location = new System.Drawing.Point(222, 168);
            this.rules_button3.Name = "rules_button3";
            this.rules_button3.Size = new System.Drawing.Size(112, 43);
            this.rules_button3.TabIndex = 12;
            this.rules_button3.Text = "Правила";
            this.rules_button3.UseVisualStyleBackColor = true;
            this.rules_button3.Click += new System.EventHandler(this.Click_Rules3);
            // 
            // rps_button
            // 
            this.rps_button.Location = new System.Drawing.Point(104, 266);
            this.rps_button.Name = "rps_button";
            this.rps_button.Size = new System.Drawing.Size(112, 43);
            this.rps_button.TabIndex = 13;
            this.rps_button.Text = " Камень - ножницы - бумага";
            this.rps_button.UseVisualStyleBackColor = true;
            this.rps_button.Click += new System.EventHandler(this.Click_Game5);
            // 
            // rules_button5
            // 
            this.rules_button5.Location = new System.Drawing.Point(222, 266);
            this.rules_button5.Name = "rules_button5";
            this.rules_button5.Size = new System.Drawing.Size(112, 43);
            this.rules_button5.TabIndex = 14;
            this.rules_button5.Text = "Правила";
            this.rules_button5.UseVisualStyleBackColor = true;
            this.rules_button5.Click += new System.EventHandler(this.Click_Rules5);
            // 
            // game4_button
            // 
            this.game4_button.Location = new System.Drawing.Point(104, 217);
            this.game4_button.Name = "game4_button";
            this.game4_button.Size = new System.Drawing.Size(112, 43);
            this.game4_button.TabIndex = 15;
            this.game4_button.Text = "Цвета и слова";
            this.game4_button.UseVisualStyleBackColor = true;
            this.game4_button.Click += new System.EventHandler(this.Click_Game4);
            // 
            // rules_button4
            // 
            this.rules_button4.Location = new System.Drawing.Point(222, 217);
            this.rules_button4.Name = "rules_button4";
            this.rules_button4.Size = new System.Drawing.Size(112, 43);
            this.rules_button4.TabIndex = 16;
            this.rules_button4.Text = "Правила";
            this.rules_button4.UseVisualStyleBackColor = true;
            this.rules_button4.Click += new System.EventHandler(this.Click_Rules4);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.rules_button4);
            this.Controls.Add(this.game4_button);
            this.Controls.Add(this.rules_button5);
            this.Controls.Add(this.rps_button);
            this.Controls.Add(this.rules_button3);
            this.Controls.Add(this.game3_button);
            this.Controls.Add(this.quit_button);
            this.Controls.Add(this.menu_label);
            this.Controls.Add(this.rules_button2);
            this.Controls.Add(this.game2_button);
            this.Controls.Add(this.leaderboard_button);
            this.Controls.Add(this.rules_button1);
            this.Controls.Add(this.clicker_button);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(816, 489);
            this.MinimumSize = new System.Drawing.Size(816, 489);
            this.Name = "Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Выберите игру!";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button clicker_button;
        private System.Windows.Forms.Button rules_button1;
        private System.Windows.Forms.Button leaderboard_button;
        private System.Windows.Forms.Button game2_button;
        private System.Windows.Forms.Button rules_button2;
        private System.Windows.Forms.Label menu_label;
        private System.Windows.Forms.Button quit_button;
        private System.Windows.Forms.Button game3_button;
        private System.Windows.Forms.Button rules_button3;
        private System.Windows.Forms.Button rps_button;
        private System.Windows.Forms.Button rules_button5;
        private System.Windows.Forms.Button game4_button;
        private System.Windows.Forms.Button rules_button4;
    }
}