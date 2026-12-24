using System;
using System.IO;
using System.Windows.Forms;

namespace Eplan.EplAddIn.CalloutsT
{
    public partial class SettingsForm : Form
    {
        private TurboSettings _current = TurboSettings.GetDefault();

        public SettingsForm()
        {
            InitializeComponent();
            // Установим путь и сразу загрузим/создадим файл
            this.tbPath.Text = SettingsLoader.GetEffectivePath();
            EnsureFileAndLoad(this.tbPath.Text);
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
                    var loaded = SettingsJson.Parse(json);
                    _current = loaded ?? TurboSettings.GetDefault();
                }
                else
                {
                    _current = TurboSettings.GetDefault();
                    var json = SettingsJson.Format(_current);
                    File.WriteAllText(path, json); // создаём новый файл по корректному пути
                }

                this.propGrid.SelectedObject = _current;

                //запомним выбранный путь, чтобы SettingsLoader.Load() читал тот же файл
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

                string baseDir = SafeDirectoryFromPath(this.tbPath.Text);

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

                var json = SettingsJson.Format(_current);
                File.WriteAllText(path, json);

                // Обновим «оригинальный путь»
                SettingsLoader.OverrideSettingsPath = path;
                SettingsLoader.SaveLastPath(path);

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