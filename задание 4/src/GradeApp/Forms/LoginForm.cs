using System;
using System.Windows.Forms;
using GradeApp.DAL;

namespace GradeApp.Forms
{
    /// <summary>Экран входа: проверка логина и пароля через DAL.</summary>
    public class LoginForm : Form
    {
        private readonly TextBox _txtLogin = new TextBox { Left = 130, Top = 20, Width = 180 };
        private readonly TextBox _txtPassword = new TextBox { Left = 130, Top = 55, Width = 180, UseSystemPasswordChar = true };
        private readonly IGradeRepository _db;

        /// <summary>Инициализирует форму входа со стандартным подключением к SQL Server.</summary>
        public LoginForm() : this(new Database()) { }

        /// <summary>Инициализирует форму входа с переданным репозиторием.</summary>
        public LoginForm(IGradeRepository db)
        {
            _db = db;
            Text = "Вход — Учёт успеваемости";
            Size = new System.Drawing.Size(360, 190);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Логин:", Left = 30, Top = 23, AutoSize = true });
            Controls.Add(_txtLogin);
            Controls.Add(new Label { Text = "Пароль:", Left = 30, Top = 58, AutoSize = true });
            Controls.Add(_txtPassword);
            Button btn = new Button { Text = "Войти", Left = 130, Top = 95, Width = 180, Height = 28 };
            btn.Click += (s, e) => Login();
            AcceptButton = btn;
            Controls.Add(btn);
        }

        private void Login()
        {
            if (string.IsNullOrWhiteSpace(_txtLogin.Text) || string.IsNullOrWhiteSpace(_txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Tuple<string, string> user = _db.Authenticate(_txtLogin.Text.Trim(), _txtPassword.Text);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка входа",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Hide();
                MessageBox.Show("Добро пожаловать, " + user.Item1 + " (" + user.Item2 + ")",
                    "Успешный вход", MessageBoxButtons.OK, MessageBoxIcon.Information);
                StudentsForm main = new StudentsForm(user.Item2, _db);
                main.ShowDialog();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных:\n" + ex.Message,
                    "Ошибка соединения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
