using System;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Eplan.EplAddIn.CalloutsT
{
    public partial class SettingsForm : Form
    {
        private TurboSettings _current = TurboSettings.GetDefault();

        public SettingsForm()
        {
            InitializeComponent();
            // Установим путь и сразу загрузим/создадим файл
            this.tbPath.Text = GetDefaultPath();
            EnsureFileAndLoad(this.tbPath.Text);
        }

        private string GetDefaultPath()
        {
            // 0) Если форма уже выбирала путь в этой сессии
            if (!string.IsNullOrEmpty(SettingsLoader.OverrideSettingsPath))
                return SettingsLoader.OverrideSettingsPath;

            // 1) Путь из прошлой сессии (реестр)
            var last = SettingsLoader.LoadLastPath();
            if (!string.IsNullOrEmpty(last))
                return last;

            // 2) Рядом с DLL (если известен путь)
            if (!string.IsNullOrEmpty(SettingsLoader.originalBasePath))
            {
                try
                {
                    var dllDir = Path.GetDirectoryName(SettingsLoader.originalBasePath);
                    if (!string.IsNullOrEmpty(dllDir) && Directory.Exists(dllDir))
                        return Path.Combine(dllDir, "settings.json");
                }
                catch { /* ignore */ }
            }
            // 3) Fallback — "Документы"
            var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return Path.Combine(documents, "settings.json");
        }
        /// <summary>
        /// Если каталог существует:
        ///   - и файл есть — загружаем;
        ///   - и файла нет — создаём с дефолтами и сохраняем.
        /// Если каталог не существует — показываем сообщение и выходим.
        /// Затем показываем результат в PropertyGrid.
        /// </summary>
        private void EnsureFileAndLoad(string rawPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(rawPath))
                {
                    MessageBox.Show(this,
                        "Укажите путь к файлу настроек.",
                        "Ошибка пути", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var path = rawPath.Trim();
                var dir = Path.GetDirectoryName(path);

                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
                {
                    MessageBox.Show(this,
                        "Указанный каталог не существует. Пожалуйста, выберите корректный путь.",
                        "Ошибка пути", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (File.Exists(path))
                {
                    var json = File.ReadAllText(path);
                    var loaded = JsonConvert.DeserializeObject<TurboSettings>(json);
                    _current = loaded ?? TurboSettings.GetDefault();
                }
                else
                {
                    _current = TurboSettings.GetDefault();
                    var json = JsonConvert.SerializeObject(_current, Formatting.Indented);
                    File.WriteAllText(path, json); // создаём новый файл по корректному пути
                }

                this.propGrid.SelectedObject = _current;

                // ВАЖНО: запомним выбранный путь, чтобы SettingsLoader.Load() читал тот же файл
                SettingsLoader.OverrideSettingsPath = path;
                SettingsLoader.SaveLastPath(path);

                this.tbPath.Text = path; // на случай нормализации
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка загрузки/создания файла настроек:\n" + ex.Message,
                    "Настройки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==== Handlers ====

        private void OnBrowse(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";

                // если путь известен — использовать его каталог, иначе из поля
                string baseDir = !string.IsNullOrEmpty(SettingsLoader.originalBasePath)
                    ? Path.GetDirectoryName(SettingsLoader.originalBasePath)
                    : SafeDirectoryFromPath(this.tbPath.Text);

                sfd.InitialDirectory = Directory.Exists(baseDir)
                    ? baseDir
                    : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                sfd.FileName = SafeFileNameFromPath(this.tbPath.Text);
                sfd.OverwritePrompt = false;
                sfd.Title = "Выберите/создайте файл настроек";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    this.tbPath.Text = sfd.FileName;
                    EnsureFileAndLoad(this.tbPath.Text);
                }
            }
        }

        private void OnReset(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Сбросить настройки к значениям по умолчанию?",
                    "Сброс", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _current = TurboSettings.GetDefault();
                this.propGrid.SelectedObject = _current;
            }
        }

        private void OnSave(object sender, EventArgs e)
        {
            try
            {
                var path = (this.tbPath.Text ?? "").Trim();
                if (string.IsNullOrWhiteSpace(path))
                {
                    MessageBox.Show(this, "Укажите путь к файлу настроек.", "Сохранение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.tbPath.Focus();
                    return;
                }

                // простая валидация значений
                if (_current.FontSize <= 0)
                    throw new InvalidOperationException("Размер шрифта должен быть > 0.");
                if (_current.PropertyId < 0)
                    throw new InvalidOperationException("ID свойства должен быть неотрицательным.");

                var dir = Path.GetDirectoryName(path);
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
                {
                    MessageBox.Show(this,
                        "Каталог для сохранения не существует. Выберите корректный путь.",
                        "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.tbPath.Focus();
                    this.tbPath.SelectAll();
                    return;
                }

                var json = JsonConvert.SerializeObject(_current, Formatting.Indented);
                File.WriteAllText(path, json);

                // Обновим «оригинальный путь»
                SettingsLoader.OverrideSettingsPath = path;
                SettingsLoader.SaveLastPath(path);

                //MessageBox.Show(this, "Настройки сохранены.", "Сохранение",
                //    MessageBoxButtons.OK, MessageBoxIcon.Information);
                var oldText = btnSave.Text;
                btnSave.Text = "✓ Сохранено";
                var revertTimer = new Timer { Interval = 1200 };
                revertTimer.Tick += delegate {
                    revertTimer.Stop();
                    btnSave.Text = oldText;
                    revertTimer.Dispose();
                };
                revertTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка сохранения:\n" + ex.Message,
                    "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnClose(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OnPathLeave(object sender, EventArgs e)
        {
            EnsureFileAndLoad(this.tbPath.Text);
        }

        private void OnPathKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                EnsureFileAndLoad(this.tbPath.Text);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // ==== Helpers ====
        private static string SafeFileNameFromPath(string path)
        {
            try { return Path.GetFileName(path); }
            catch { return "settings.json"; }
        }

        private static string SafeDirectoryFromPath(string path)
        {
            try
            {
                var dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) return dir;
            }
            catch { }
            return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }
    }
}