using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4App
{
    public class TestForm : Form
    {
        private readonly string[] questions =
        {
            "Git — распределённая система контроля версий?",
            "Команда git commit отправляет изменения на GitHub?",
            "Файл .gitignore исключает файлы из репозитория?"
        };
        private readonly bool[] answers = { true, false, true };
        private int index;
        private int score;
        private readonly Label questionLabel = new Label();

        public TestForm()
        {
            Text = "Тест по Git";
            Size = new Size(460, 220);
            StartPosition = FormStartPosition.CenterScreen;

            questionLabel.AutoSize = true;
            questionLabel.Location = new Point(20, 20);
            Controls.Add(questionLabel);

            var yes = new Button { Text = "Да", Location = new Point(20, 90), Size = new Size(100, 32) };
            var no = new Button { Text = "Нет", Location = new Point(140, 90), Size = new Size(100, 32) };
            yes.Click += (s, e) => Answer(true);
            no.Click += (s, e) => Answer(false);
            Controls.Add(yes);
            Controls.Add(no);

            ShowQuestion();
        }

        private void ShowQuestion()
        {
            questionLabel.Text = $"Вопрос {index + 1}/{questions.Length}: {questions[index]}";
        }

        private void Answer(bool value)
        {
            if (value == answers[index]) score++;
            index++;
            if (index < questions.Length)
            {
                ShowQuestion();
                return;
            }
            MessageBox.Show($"Правильных ответов: {score} из {questions.Length}", "Результат");
            Close();
        }
    }
}
