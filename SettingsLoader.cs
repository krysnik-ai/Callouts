using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Windows.Forms;

namespace Eplan.EplAddIn.CalloutsT
{
    public static class SettingsLoader
    {
        public static void SaveLastPath(string path)
        {
            try
            {
                using (var key = Registry.CurrentUser.CreateSubKey(RegKey))
                {
                    if (key != null) key.SetValue(RegValue, path ?? "", RegistryValueKind.String);
                }
            }
            catch { /* без падений */ }
        }

        public static string LoadLastPath()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RegKey))
                {
                    var v = key == null ? null : key.GetValue(RegValue) as string;
                    return string.IsNullOrWhiteSpace(v) ? "" : v.Trim();
                }
            }
            catch { return ""; }
        }

        /// Определяем «эффективный» путь к файлу настроек
        public static string GetEffectivePath()
        {
            // 1) Явный путь, заданный формой в текущей сессии
            if (!string.IsNullOrWhiteSpace(OverrideSettingsPath))
                return OverrideSettingsPath.Trim();

            // 2) Путь, сохранённый в прошлой сессии
            var regPath = LoadLastPath();
            if (!string.IsNullOrWhiteSpace(regPath))
                return regPath;

            // 3) По умолчанию — рядом с DLL аддина
            if (!string.IsNullOrWhiteSpace(originalBasePath))
            {
                try
                {
                    var dllDir = Path.GetDirectoryName(originalBasePath.Trim());
                    if (!string.IsNullOrEmpty(dllDir) && Directory.Exists(dllDir))
                        return Path.Combine(dllDir, DefaultFileName);
                }
                catch { /* fallback ниже */ }
            }

            // 4) Самый последний вариант — Документы
            var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return Path.Combine(documents, DefaultFileName);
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
                var settings = JsonConvert.DeserializeObject<TurboSettings>(json);
                return settings ?? TurboSettings.GetDefault();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при чтении настроек: " + ex.Message + ". Используются значения по умолчанию.");
                return TurboSettings.GetDefault();
            }
        }
        public static string originalBasePath = "";
        public static string OverrideSettingsPath = "";
        private static readonly string DefaultFileName = "settings.json";
        private const string RegKey = @"Software\Turboserv\CalloutsT";
        private const string RegValue = "SettingsPath";
    }
    
}
