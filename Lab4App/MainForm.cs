using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4App
{
    public class MainForm : Form
    {
        private readonly Label titleLabel = new Label();

        public MainForm()
        {
            Text = "Лабораторная работа №4";
            Size = new Size(420, 260);
            StartPosition = FormStartPosition.CenterScreen;

            titleLabel.Text = "Главная форма: авторизация + тест";
            titleLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 20);
            Controls.Add(titleLabel);

            var openButton = new Button
            {
                Text = "Открыть вторую форму",
                Location = new Point(20, 80),
                Size = new Size(180, 32)
            };
            openButton.Click += OpenSecondForm;
            Controls.Add(openButton);

            var exitButton = new Button
            {
                Text = "Выход",
                Location = new Point(220, 80),
                Size = new Size(120, 32)
            };
            exitButton.Click += (s, e) => Close();
            Controls.Add(exitButton);

            var testButton = new Button
            {
                Text = "Пройти тест",
                Location = new Point(20, 130),
                Size = new Size(180, 32)
            };
            testButton.Click += (s, e) =>
            {
                using (var test = new TestForm()) test.ShowDialog();
            };
            Controls.Add(testButton);
        }

        private void OpenSecondForm(object sender, EventArgs e)
        {
            Hide();
            using (var second = new SecondForm())
            {
                second.ShowDialog();
            }
            Show();
        }
    }
}
