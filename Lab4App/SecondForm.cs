using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4App
{
    public class SecondForm : Form
    {
        public SecondForm()
        {
            Text = "Вторая форма";
            Size = new Size(380, 200);
            StartPosition = FormStartPosition.CenterScreen;

            var info = new Label
            {
                Text = "Вы перешли на вторую форму.",
                AutoSize = true,
                Location = new Point(20, 20)
            };
            Controls.Add(info);

            var backButton = new Button
            {
                Text = "Назад",
                Location = new Point(20, 80),
                Size = new Size(120, 32)
            };
            backButton.Click += (s, e) => Close();
            Controls.Add(backButton);
        }
    }
}
