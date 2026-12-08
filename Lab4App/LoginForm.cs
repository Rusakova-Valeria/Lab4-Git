using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4App
{
    public class LoginForm : Form
    {
        private readonly TextBox loginBox = new TextBox();
        private readonly TextBox passwordBox = new TextBox();

        public LoginForm()
        {
            Text = "Авторизация";
            Size = new Size(320, 220);
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Логин:", Location = new Point(20, 24), AutoSize = true });
            loginBox.Location = new Point(100, 20);
            loginBox.Width = 170;
            Controls.Add(loginBox);

            Controls.Add(new Label { Text = "Пароль:", Location = new Point(20, 64), AutoSize = true });
            passwordBox.Location = new Point(100, 60);
            passwordBox.Width = 170;
            passwordBox.UseSystemPasswordChar = true;
            Controls.Add(passwordBox);

            var okButton = new Button { Text = "Войти", Location = new Point(100, 110), Size = new Size(100, 32) };
            okButton.Click += CheckLogin;
            Controls.Add(okButton);
            AcceptButton = okButton;
        }

        private void CheckLogin(object sender, EventArgs e)
        {
            if (loginBox.Text == "admin" && passwordBox.Text == "12345")
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            MessageBox.Show("Неверный логин или пароль", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
