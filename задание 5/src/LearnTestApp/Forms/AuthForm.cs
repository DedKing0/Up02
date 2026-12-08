using System;
using System.Windows.Forms;
using LearnTestApp.Storage;

namespace LearnTestApp.Forms
{
    /// <summary>Экран входа и регистрации пользователя.</summary>
    public class AuthForm : Form
    {
        private readonly ContentStorage _storage = new ContentStorage();
        private readonly TextBox _txtLogin = new TextBox { Left = 130, Top = 20, Width = 180 };
        private readonly TextBox _txtPass = new TextBox { Left = 130, Top = 52, Width = 180, UseSystemPasswordChar = true };
        private readonly TextBox _txtName = new TextBox { Left = 130, Top = 84, Width = 180 };

        /// <summary>Инициализирует форму входа и регистрации.</summary>
        public AuthForm()
        {
            Text = "Обучающее приложение — вход";
            Size = new System.Drawing.Size(360, 215);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Логин:", Left = 30, Top = 23, AutoSize = true });
            Controls.Add(_txtLogin);
            Controls.Add(new Label { Text = "Пароль:", Left = 30, Top = 55, AutoSize = true });
            Controls.Add(_txtPass);
            Controls.Add(new Label { Text = "Имя (рег.):", Left = 30, Top = 87, AutoSize = true });
            Controls.Add(_txtName);

            Button btnIn = new Button { Text = "Войти", Left = 40, Top = 128, Width = 120, Height = 28 };
            btnIn.Click += (s, e) => SubmitAuth(false);
            Button btnReg = new Button { Text = "Регистрация", Left = 180, Top = 128, Width = 130, Height = 28 };
            btnReg.Click += (s, e) => SubmitAuth(true);
            AcceptButton = btnIn;
            Controls.Add(btnIn);
            Controls.Add(btnReg);
        }

        private void SubmitAuth(bool register)
        {
            User user;
            if (register)
            {
                string err;
                if (!_storage.RegisterUser(_txtLogin.Text, _txtPass.Text, _txtName.Text, out err))
                {
                    MessageBox.Show(err, "Регистрация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                user = _storage.Authenticate(_txtLogin.Text, _txtPass.Text);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(_txtLogin.Text) || string.IsNullOrWhiteSpace(_txtPass.Text))
                {
                    MessageBox.Show("Заполните логин и пароль.", "Вход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                user = _storage.Authenticate(_txtLogin.Text, _txtPass.Text);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            Hide();
            new MainForm(user.Login, user.FullName, _storage).ShowDialog();
            Close();
        }
    }
}
