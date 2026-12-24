using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Eplan.EplAddIn.CalloutsT
{
    /// <summary>Кнопка со стрелкой в строке «Слой»: список слоёв проекта. Вписать имя вручную тоже можно.</summary>
    public class LayerEditor : UITypeEditor
    {
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.DropDown;
        }

        public override bool IsDropDownResizable
        {
            get { return true; }
        }

        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            var service = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
            if (service == null) return value;

            List<LayerInfo> layers;
            try
            {
                layers = ProjectLayers.Read();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось прочитать слои проекта: " + ex.Message,
                    "Настройки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return value;
            }
            if (layers == null)
            {
                MessageBox.Show("Откройте проект, чтобы выбрать слой из списка, или впишите имя слоя вручную.",
                    "Настройки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return value;
            }

            using (var list = new LayerList(layers, value as string, service.CloseDropDown))
            {
                service.DropDownControl(list);
                return list.SelectedLayer ?? value;
            }
        }
    }

    /// <summary>Список слоёв с описаниями и строкой поиска: в проекте EPLAN слоёв несколько сотен.</summary>
    internal class LayerList : UserControl
    {
        private readonly List<LayerInfo> _layers;
        private readonly string _current;
        private readonly System.Action _close;
        private readonly TextBox _filter = new TextBox();
        private readonly ListView _list = new ListView();

        public LayerList(List<LayerInfo> layers, string current, System.Action close)
        {
            _layers = layers;
            _current = current;
            _close = close;

            var caption = new Label { Text = "Поиск:", AutoSize = true, Anchor = AnchorStyles.Left };
            _filter.Dock = DockStyle.Fill;
            var top = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, RowCount = 1, Height = _filter.Height + 8 };
            top.ColumnStyles.Add(new ColumnStyle());
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            top.Controls.Add(caption, 0, 0);
            top.Controls.Add(_filter, 1, 0);

            _list.Dock = DockStyle.Fill;
            _list.View = View.Details;
            _list.FullRowSelect = true;
            _list.MultiSelect = false;
            _list.HideSelection = false;
            _list.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            _list.Columns.Add("Слой", 120);
            _list.Columns.Add("Описание", 260);

            Controls.Add(_list);
            Controls.Add(top);
            Size = new Size(420, 300);

            Fill();
            _filter.TextChanged += delegate { Fill(); };
            _filter.KeyDown += OnFilterKeyDown;
            // ListView не всегда сообщает и о щелчке, и об отпускании кнопки, поэтому учитываются оба события.
            _list.MouseClick += OnListMouse;
            _list.MouseUp += OnListMouse;
        }

        /// <summary>null, если слой не выбран.</summary>
        public string SelectedLayer { get; private set; }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                Accept();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        /// <summary>Стрелка вниз переводит из строки поиска в список.</summary>
        private void OnFilterKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Down || _list.Items.Count == 0) return;
            if (_list.SelectedItems.Count == 0) _list.Items[0].Selected = true;
            _list.SelectedItems[0].Focused = true;
            _list.Focus();
            e.Handled = true;
        }

        private void OnListMouse(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && _list.GetItemAt(e.X, e.Y) != null) Accept();
        }

        private void Fill()
        {
            string filter = _filter.Text.Trim();
            _list.BeginUpdate();
            _list.Items.Clear();
            foreach (LayerInfo layer in _layers)
            {
                if (!Contains(layer.Name, filter) && !Contains(layer.Description, filter)) continue;
                ListViewItem item = _list.Items.Add(layer.Name);
                item.SubItems.Add(layer.Description);
                if (layer.Name == _current) item.Selected = true;
            }
            _list.EndUpdate();
            if (_list.SelectedItems.Count == 0 && filter.Length > 0 && _list.Items.Count > 0)
                _list.Items[0].Selected = true;
            if (_list.SelectedItems.Count > 0) _list.SelectedItems[0].EnsureVisible();
        }

        private void Accept()
        {
            if (SelectedLayer != null || _list.SelectedItems.Count == 0) return;
            SelectedLayer = _list.SelectedItems[0].Text;
            _close();
        }

        private static bool Contains(string text, string part)
        {
            return text != null && text.IndexOf(part, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }
    }
}
