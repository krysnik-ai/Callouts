using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using Eplan.EplApi.Gui;
using System;
using System.Windows.Forms;

namespace Eplan.EplAddIn.CalloutsT
{
    public class AddIn : IEplAddIn, IEplAddInShadowCopy
    {
        public bool OnExit()
        {
            return true;
        }
        public bool OnInit()
        {
            return true;
        }
        public bool OnInitGui()
        {
            //Settings oSettings = new Settings();
            //oSettings.SetBoolSetting("USER.EnfMVC.ContextMenuSetting.ShowExtended", true, 0);
            return true;
        }

        public bool OnRegister(ref bool bLoadOnStart)
        {
            //Иконки в формате svg для темной схемы
            var svgContentCallout = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"16pt\" height=\"16pt\" viewBox=\"0 0 16 16\">" +
                                        "<rect width=\"11.606875\" height=\"1.3794038\" x=\"-8.9644842\" y=\"13.281489\" transform=\"rotate(-72.317202)\" style=\"fill:#ffffff;fill-opacity:1;stroke-width:1.75009\" />" +
                                        "<rect width=\"8.1770067\" height=\"1.3794038\" x=\"2.1498816\" y=\"11.780853\" style=\"fill:#ffffff;fill-opacity:1;stroke-width:1.46893\" />" +
                                        "<ellipse cx=\"2.1924553\" cy=\"12.402992\" rx=\"1.6830084\" ry=\"1.625157\" style=\"fill:#ff0000;fill-opacity:1;stroke-width:1.74266\" />" +
                                        "<ellipse cx=\"10.336619\" cy=\"12.452638\" rx=\"1.6830084\" ry=\"1.625157\" style=\"fill:#ff0000;fill-opacity:1;stroke-width:1.74266\" />" +
                                        "<text x=\"2.8085165\" y=\"9.8670864\" style=\"font-size:10px;fill:#ffffff;fill-opacity:1;stroke-width:0.75\">" +
                                            "<tspan style=\"font-weight:bold;font-family:Arial;-inkscape-font-specification:'Arial Bold';font-size:10px;stroke-width:0.75\">X</tspan>" +
                                            "</text>" +
                                            "<ellipse cx=\"14.030966\" cy=\"1.9473939\" rx=\"1.6830084\" ry=\"1.625157\" style=\"fill:#ff0000;fill-opacity:1;stroke-width:1.74266\" />" +
                                    "</svg>";
            //Иконки в формате svg для светлой схемы
            Settings oSettings = new Settings();
            int colorScheme = oSettings.GetNumericSetting("USER.MF.GuiColorScheme", 0); // 0=Default 1=Dark 2=Light
            if (colorScheme != 1)
            {
                svgContentCallout = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"16pt\" height=\"16pt\" viewBox=\"0 0 16 16\">" +
                                        "<rect width=\"11.606875\" height=\"1.3794038\" x=\"-8.9644842\" y=\"13.281489\" transform=\"rotate(-72.317202)\" style=\"fill:#000000;fill-opacity:1;stroke-width:1.75009\" />" +
                                        "<rect width=\"8.1770067\" height=\"1.3794038\" x=\"2.1498816\" y=\"11.780853\" style=\"fill:#000000;fill-opacity:1;stroke-width:1.46893\" />" +
                                        "<ellipse cx=\"2.1924553\" cy=\"12.402992\" rx=\"1.6830084\" ry=\"1.625157\" style=\"fill:#ff0000;fill-opacity:1;stroke-width:1.74266\" />" +
                                        "<ellipse cx=\"10.336619\" cy=\"12.452638\" rx=\"1.6830084\" ry=\"1.625157\" style=\"fill:#ff0000;fill-opacity:1;stroke-width:1.74266\" />" +
                                        "<text x=\"2.8085165\" y=\"9.8670864\" style=\"font-size:10px;fill:#000000;fill-opacity:1;stroke-width:0.75\">" +
                                            "<tspan style=\"font-weight:bold;font-family:Arial;-inkscape-font-specification:'Arial Bold';font-size:10px;stroke-width:0.75;fill:#000000\">X</tspan>" +
                                            "</text>" +
                                            "<ellipse cx=\"14.030966\" cy=\"1.9473939\" rx=\"1.6830084\" ry=\"1.625157\" style=\"fill:#ff0000;fill-opacity:1;stroke-width:1.74266\" />" +
                                    "</svg>";
            }
            var ribbonBar = new RibbonBar();
            var tab = ribbonBar.AddTab("Тестирование");
            var commandGroup = tab.AddCommandGroup("Для тестирования");
            // Третья кнопка выноска с указанием координат
            RibbonIcon ribbonIconCallout = ribbonBar.AddIcon(svgContentCallout);
            RibbonCommandInfo ribbonCommandInfoCalloutFreePosition = new RibbonCommandInfo("Выноска", "Callout")
            {
                Tooltip = "Добавить свойство на выноске с указанием позиции выноски",
                Description = "Для одного выделенного элемента обзора модели добавляется свойства, содержащееномер позиции на отдельной выноске",
                Icon = ribbonIconCallout,
                IndexButtonPosition = 0
            };
            commandGroup.AddCommand(ribbonCommandInfoCalloutFreePosition);
            commandGroup.AddCommand("Настройки", "OpenSettings");
            bLoadOnStart = true;
            return true;
        }

        public bool OnUnregister()
        {
            var ribbonBar = new RibbonBar();
            var tab = ribbonBar.GetTab("Тестирование");
            var commandGroup = tab.GetCommandGroup("Для тестирования");
            commandGroup.Remove();
            tab.Remove();
            return true;
        }
        public void OnBeforeInit(string strOriginalAssemblyPath)
        {
            SettingsLoader.originalBasePath = strOriginalAssemblyPath;
        }
    }
}
