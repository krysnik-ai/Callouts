using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Gui;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Eplan.EplAddIn.CalloutsT
{
    public class SettingsAction : IEplAction
    {
        public bool Execute(ActionCallingContext oActionCallingContext)
        {
            try
            {
                using (var form = new SettingsForm())
                {
                    // Попробуем показать диалог поверх главного окна EPLAN
                    var ownerHandle = Process.GetCurrentProcess().MainWindowHandle;
                    ownerHandle = Process.GetCurrentProcess().MainWindowHandle;
                    if (ownerHandle != IntPtr.Zero)
                    {
                        var owner = new Win32Window(ownerHandle);
                        form.ShowDialog(owner);
                    }
                    else
                    {
                       // form.ShowDialog(); // запасной вариант
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при открытии настроек:\n" + ex.Message,
                    "Настройки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return true;
        }

        public void GetActionProperties(ref ActionProperties actionProperties)
        {
        
        }

        public bool OnRegister(ref string Name, ref int Ordinal)
        {
            Name = "OpenSettings";
            Ordinal = 20;
            return true;
        }

        private class Win32Window : IWin32Window
        {
            public Win32Window(IntPtr handle) { Handle = handle; }
            public IntPtr Handle { get; private set; }
        }

    }
}
