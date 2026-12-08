using System;
using System.Drawing;
using System.Windows.Forms;
using MyComponents.Validation;

namespace MyComponents.Controls
{
    /// <summary>
    /// Элемент управления: подпись + поле ввода с настраиваемой проверкой данных.
    /// Свойство IsValid отражает результат последней проверки; при ошибке поле подсвечивается.
    /// </summary>
    public class LabeledTextBox : UserControl
    {
        private readonly Label _label;
        private readonly TextBox _textBox;
        private bool _isValid = true;

        /// <summary>Текст подписи слева от поля ввода.</summary>
        public string Caption
        {
            get { return _label.Text; }
            set { _label.Text = value; }
        }

        /// <summary>Текст элемента ввода.</summary>
        public override string Text
        {
            get { return _textBox.Text; }
            set { _textBox.Text = value; }
        }

        /// <summary>Функция проверки: возвращает (корректно, текст ошибки). Если не задана — проверка не выполняется.</summary>
        public Func<string, Tuple<bool, string>> ValidationRule { get; set; }

        /// <summary>Результат последней проверки (true, если проверка не задана).</summary>
        public bool IsValid
        {
            get { return _isValid; }
            private set { _isValid = value; }
        }

        /// <summary>Текст последней ошибки валидации.</summary>
        public string ErrorMessage { get; private set; }

        /// <summary>Событие изменения статуса валидации поля.</summary>
        public event EventHandler ValidationChanged;

        /// <summary>Создаёт новый экземпляр LabeledTextBox.</summary>
        public LabeledTextBox()
        {
            Height = 32;
            Width = 360;
            _label = new Label { AutoSize = false, Width = 140, Height = 22, TextAlign = ContentAlignment.MiddleRight, Top = 5, Left = 0 };
            _textBox = new TextBox { Left = 148, Top = 5, Width = Width - 152, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(_label);
            Controls.Add(_textBox);
            _textBox.TextChanged += (s, e) => ValidateInput();
        }

        /// <summary>Выполняет проверку по ValidationRule и подсвечивает поле при ошибке.</summary>
        public bool ValidateInput()
        {
            if (ValidationRule == null)
            {
                IsValid = true;
                ErrorMessage = string.Empty;
                _textBox.BackColor = SystemColors.Window;
                _label.ForeColor = SystemColors.ControlText;
                return true;
            }
            Tuple<bool, string> result = ValidationRule(_textBox.Text);
            IsValid = result.Item1;
            ErrorMessage = result.Item2;
            _textBox.BackColor = IsValid ? SystemColors.Window : Color.MistyRose;
            _label.ForeColor = IsValid ? SystemColors.ControlText : Color.Firebrick;
            EventHandler handler = ValidationChanged;
            if (handler != null) handler(this, EventArgs.Empty);
            return IsValid;
        }

        /// <summary>Готовое правило: целое число в диапазоне [min, max].</summary>
        public static Func<string, Tuple<bool, string>> IntRule(int min, int max)
        {
            return v => Validator.IsIntInRange(v, min, max)
                ? Tuple.Create(true, string.Empty)
                : Tuple.Create(false, string.Format("Введите целое число от {0} до {1}", min, max));
        }

        /// <summary>Готовое правило: непустая строка.</summary>
        public static Func<string, Tuple<bool, string>> RequiredRule()
        {
            return v => Validator.IsNonEmpty(v)
                ? Tuple.Create(true, string.Empty)
                : Tuple.Create(false, "Поле не может быть пустым");
        }
    }
}
