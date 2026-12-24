using Microsoft.Win32;
using System;
using System.IO;
using System.Windows.Forms;

namespace Eplan.EplAddIn.CalloutsT
{
    public static class SettingsLoader
    {
        public static string originalBasePath = "";
        public static string OverrideSettingsPath = "";

        private const string DefaultFolderName = "eplan.callouts";
        private const string DefaultFileName = "settings.json";
        private const string AddInFileName = "Eplan.EplAddIn.CalloutsT.dll";
        private const string RegKey = @"Software\Turboserv\CalloutsT";

        /// <summary>Свой путь к файлу настроек. Пустая строка: файл по умолчанию.</summary>
        private const string RegCustomPath = "CustomSettingsPath";

        /// <summary>Значение прежних версий: туда попадал и путь рядом с DLL, даже если его никто не выбирал.</summary>
        private const string RegOldPath = "SettingsPath";

        /// <summary>%LocalAppData%\eplan.callouts\settings.json</summary>
        public static string DefaultPath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    DefaultFolderName, DefaultFileName);
            }
        }

        public static void SaveLastPath(string path)
        {
            bool isDefault = string.Equals(path, DefaultPath, StringComparison.OrdinalIgnoreCase);
            WriteRegistry(RegCustomPath, isDefault ? "" : path ?? "");
        }

        /// Определяем «эффективный» путь к файлу настроек
        public static string GetEffectivePath()
        {
            // 1) Явный путь, заданный формой в текущей сессии
            if (!string.IsNullOrWhiteSpace(OverrideSettingsPath))
                return OverrideSettingsPath.Trim();

            // 2) Свой путь, выбранный в прошлой сессии
            string custom = ReadRegistry(RegCustomPath) ?? TakeOverOldSettings();
            if (custom.Length > 0)
                return custom;

            // 3) По умолчанию: папка пользователя Windows
            CreateDefaultFile(null);
            return DefaultPath;
        }

        public static TurboSettings Load()
        {
            try
            {
                var settingsPath = GetEffectivePath();
                var dir = Path.GetDirectoryName(settingsPath);

                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
                {
                    MessageBox.Show("Каталог настроек не найден. Используются значения по умолчанию.");
                    return TurboSettings.GetDefault();
                }

                if (!File.Exists(settingsPath))
                {
                    MessageBox.Show("JSON-файл не найден: " + settingsPath + ". Используются значения по умолчанию.");
                    return TurboSettings.GetDefault();
                }

                var json = File.ReadAllText(settingsPath);
                var settings = SettingsJson.Parse(json);
                return settings ?? TurboSettings.GetDefault();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при чтении настроек: " + ex.Message + ". Используются значения по умолчанию.");
                return TurboSettings.GetDefault();
            }
        }

        /// <summary>
        /// Первый запуск после прежней версии. Файл рядом с DLL переносится в папку пользователя,
        /// а путь, выбранный в другом месте (например, общий файл в сети), остаётся в силе.
        /// </summary>
        private static string TakeOverOldSettings()
        {
            string custom = "";
            string old = ReadRegistry(RegOldPath) ?? "";
            if (old.Length > 0 && File.Exists(old))
            {
                if (IsNextToAddIn(old)) CreateDefaultFile(old);
                else custom = old;
            }
            else
            {
                string supplied = FileNextToThisAddIn();
                if (supplied != null) CreateDefaultFile(supplied);
            }
            WriteRegistry(RegCustomPath, custom);
            return custom;
        }

        /// <summary>Существующий файл не меняется.</summary>
        private static void CreateDefaultFile(string source)
        {
            try
            {
                if (File.Exists(DefaultPath)) return;
                string json = source == null
                    ? SettingsJson.Format(TurboSettings.GetDefault())
                    : File.ReadAllText(source);
                Directory.CreateDirectory(Path.GetDirectoryName(DefaultPath));
                File.WriteAllText(DefaultPath, json);
            }
            catch { /* о недоступном файле сообщит Load или окно настроек */ }
        }

        private static bool IsNextToAddIn(string path)
        {
            try { return File.Exists(Path.Combine(Path.GetDirectoryName(path), AddInFileName)); }
            catch { return false; }
        }

        private static string FileNextToThisAddIn()
        {
            try
            {
                string path = Path.Combine(Path.GetDirectoryName(originalBasePath.Trim()), DefaultFileName);
                return File.Exists(path) ? path : null;
            }
            catch { return null; }
        }

        /// <summary>null, если значения нет.</summary>
        private static string ReadRegistry(string name)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RegKey))
                {
                    var value = key == null ? null : key.GetValue(name) as string;
                    return value == null ? null : value.Trim();
                }
            }
            catch { return null; }
        }

        private static void WriteRegistry(string name, string value)
        {
            try
            {
                using (var key = Registry.CurrentUser.CreateSubKey(RegKey))
                {
                    if (key != null) key.SetValue(name, value, RegistryValueKind.String);
                }
            }
            catch { /* без падений */ }
        }
    }
}
