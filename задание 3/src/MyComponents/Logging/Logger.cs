using System;
using System.IO;

namespace MyComponents.Logging
{
    /// <summary>Простой файловый логгер: пишет события приложения в лог-файл с отметкой времени.</summary>
    public static class Logger
    {
        private static readonly object SyncRoot = new object();
        private static string _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.log");

        /// <summary>Путь к файлу журнала (по умолчанию — рядом с приложением).</summary>
        public static string LogFilePath
        {
            get { return _logFilePath; }
            set { _logFilePath = value; }
        }

        /// <summary>Событие, возникающее при добавлении новой строки в журнал.</summary>
        public static event Action<string> LogWritten;

        /// <summary>Записывает строку в журнал. Уровень: INFO, WARN, ERROR.</summary>
        public static void Log(string level, string message)
        {
            string line = string.Format("{0:yyyy-MM-dd HH:mm:ss} [{1}] {2}", DateTime.Now, level, message);
            lock (SyncRoot)
            {
                try
                {
                    File.AppendAllText(_logFilePath, line + Environment.NewLine);
                }
                catch (IOException)
                {
                    // Журнал не должен нарушать работу приложения
                }
            }
            Action<string> handler = LogWritten;
            if (handler != null) handler(line);
        }

        /// <summary>Записывает информационное сообщение.</summary>
        public static void Info(string message) { Log("INFO", message); }

        /// <summary>Записывает предупреждение.</summary>
        public static void Warn(string message) { Log("WARN", message); }

        /// <summary>Записывает сообщение об ошибке.</summary>
        public static void Error(string message) { Log("ERROR", message); }
    }
}
