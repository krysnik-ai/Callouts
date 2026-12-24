using Eplan.EplApi.Base;
using Eplan.EplApi.Gui;

namespace Eplan.EplAddIn.CalloutsT
{
    /// <summary>
    /// Группа кнопок add-in на стандартной вкладке EPLAN «Расширения». Своих вкладок add-in не создаёт
    /// и чужих не удаляет: при выгрузке убирается только эта группа.
    /// </summary>
    public static class RibbonButtons
    {
        public const string GroupName = "Callouts";

        public static void Add(RibbonBar ribbonBar, string svgCallout)
        {
            RibbonTab tab = FindExtensionsTab(ribbonBar);
            if (tab == null)
                throw new BaseException("Не найдена вкладка «Расширения».", MessageLevel.Error);

            // Группа могла остаться от прошлой загрузки, тогда кнопки появились бы дважды.
            RemoveGroup(tab);
            RibbonCommandGroup group = tab.AddCommandGroup(GroupName);
            if (group == null)
                throw new BaseException("EPLAN не создал группу кнопок на вкладке «Расширения».", MessageLevel.Error);

            group.AddCommand(new RibbonCommandInfo("Выноска", "Callout")
            {
                Tooltip = "Добавить свойство на выноске с указанием позиции выноски",
                Description = "Для одного выделенного элемента обзора модели добавляется свойства, содержащее значение свойства на отдельной выноске",
                Icon = ribbonBar.AddIcon(svgCallout),
                IndexButtonPosition = 0
            });
            group.AddCommand("Настройки", "OpenSettings");
        }

        public static void Remove(RibbonBar ribbonBar)
        {
            RibbonTab tab = FindExtensionsTab(ribbonBar);
            if (tab != null) RemoveGroup(tab);
        }

        private static void RemoveGroup(RibbonTab tab)
        {
            foreach (RibbonCommandGroup group in tab.CommandGroups)
            {
                if (group.Name != GroupName) continue;
                group.Remove();
                return;
            }
        }

        private static RibbonTab FindExtensionsTab(RibbonBar ribbonBar)
        {
            foreach (RibbonTab tab in ribbonBar.Tabs)
            {
                if (!tab.IsCustom && (IsExtensions(tab.DisplayName) || IsExtensions(tab.Name)))
                    return tab;
            }
            // Другой язык интерфейса. В API вкладка «Расширения» называется AdditionalTools.
            return ribbonBar.GetDefaultTab(RibbonTab.DefaultRibbonTabs.AdditionalTools);
        }

        private static bool IsExtensions(string name)
        {
            return name == "Расширения" || name == "Extensions";
        }
    }
}
