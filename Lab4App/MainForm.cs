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

            titleLabel.Text = "Главная форма";
            titleLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 20);
            Controls.Add(titleLabel);
        }
    }
}
