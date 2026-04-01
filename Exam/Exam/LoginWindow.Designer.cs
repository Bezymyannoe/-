namespace Exam
{
    partial class LoginWindow
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginWindow));
            this.password_textbox = new System.Windows.Forms.TextBox();
            this.login_button = new System.Windows.Forms.Button();
            this.question_link = new System.Windows.Forms.LinkLabel();
            this.login_textbox = new System.Windows.Forms.TextBox();
            this.login_label = new System.Windows.Forms.Label();
            this.password_label = new System.Windows.Forms.Label();
            this.guest_link = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // password_textbox
            // 
            this.password_textbox.Location = new System.Drawing.Point(50, 218);
            this.password_textbox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.password_textbox.Name = "password_textbox";
            this.password_textbox.Size = new System.Drawing.Size(200, 21);
            this.password_textbox.TabIndex = 1;
            this.password_textbox.UseSystemPasswordChar = true;
            // 
            // login_button
            // 
            this.login_button.Location = new System.Drawing.Point(50, 269);
            this.login_button.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.login_button.Name = "login_button";
            this.login_button.Size = new System.Drawing.Size(200, 40);
            this.login_button.TabIndex = 2;
            this.login_button.Text = "Войти";
            this.login_button.UseVisualStyleBackColor = true;
            this.login_button.Click += new System.EventHandler(this.Click_Login);
            // 
            // question_link
            // 
            this.question_link.Location = new System.Drawing.Point(125, 418);
            this.question_link.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.question_link.Name = "question_link";
            this.question_link.Size = new System.Drawing.Size(170, 19);
            this.question_link.TabIndex = 4;
            this.question_link.TabStop = true;
            this.question_link.Text = "Зачем мне регистрироваться?";
            this.question_link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.Click_Question);
            // 
            // login_textbox
            // 
            this.login_textbox.Location = new System.Drawing.Point(50, 172);
            this.login_textbox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.login_textbox.Name = "login_textbox";
            this.login_textbox.Size = new System.Drawing.Size(200, 21);
            this.login_textbox.TabIndex = 5;
            // 
            // login_label
            // 
            this.login_label.Location = new System.Drawing.Point(50, 149);
            this.login_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.login_label.Name = "login_label";
            this.login_label.Size = new System.Drawing.Size(200, 20);
            this.login_label.TabIndex = 6;
            this.login_label.Text = "Логин";
            this.login_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // password_label
            // 
            this.password_label.Location = new System.Drawing.Point(50, 195);
            this.password_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.password_label.Name = "password_label";
            this.password_label.Size = new System.Drawing.Size(200, 20);
            this.password_label.TabIndex = 7;
            this.password_label.Text = "Пароль";
            this.password_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guest_link
            // 
            this.guest_link.Location = new System.Drawing.Point(50, 316);
            this.guest_link.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.guest_link.Name = "guest_link";
            this.guest_link.Size = new System.Drawing.Size(200, 19);
            this.guest_link.TabIndex = 8;
            this.guest_link.TabStop = true;
            this.guest_link.Text = "Войти гостем";
            this.guest_link.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.guest_link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.Click_Guest);
            // 
            // LoginWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(304, 441);
            this.Controls.Add(this.guest_link);
            this.Controls.Add(this.password_label);
            this.Controls.Add(this.login_label);
            this.Controls.Add(this.login_textbox);
            this.Controls.Add(this.question_link);
            this.Controls.Add(this.login_button);
            this.Controls.Add(this.password_textbox);
            this.Font = new System.Drawing.Font("Roboto", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.MaximumSize = new System.Drawing.Size(320, 480);
            this.MinimumSize = new System.Drawing.Size(320, 480);
            this.Name = "LoginWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Вход в систему";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox password_textbox;
        private System.Windows.Forms.Button login_button;
        private System.Windows.Forms.LinkLabel question_link;
        private System.Windows.Forms.TextBox login_textbox;
        private System.Windows.Forms.Label login_label;
        private System.Windows.Forms.Label password_label;
        private System.Windows.Forms.LinkLabel guest_link;
    }
}

