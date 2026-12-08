using System.Windows.Forms;

namespace MyComponents.Controls
{
    /// <summary>Диалог подтверждения действия (обёртка над MessageBox с единым оформлением).</summary>
    public static class ConfirmHelper
    {
        /// <summary>Показывает диалог подтверждения и возвращает true при ответе «Да».</summary>
        public static bool Ask(string question, string title = "Подтверждение")
        {
            return MessageBox.Show(question, title, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }
    }
}
