using Eplan.EplApi.Base;
using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.Graphics;
using Eplan.EplApi.HEServices;
using System;
using System.Collections.Generic;

namespace Eplan.EplAddIn.CalloutsT
{
    public class LayerInfo
    {
        public string Name;
        public string Description;
    }

    public static class ProjectLayers
    {
        /// <summary>Слои текущего проекта по алфавиту. null, если проект не открыт.</summary>
        public static List<LayerInfo> Read()
        {
            Project project = new SelectionSet().GetCurrentProject(false);
            if (project == null) return null;

            ISOCode.Language language = new Languages().GuiLanguage.GetNumber();
            var layers = new List<LayerInfo>();
            foreach (GraphicalLayer layer in project.LayerTable.Layers)
                layers.Add(new LayerInfo { Name = layer.Name, Description = DescriptionOf(layer, language) });
            layers.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
            return layers;
        }

        private static string DescriptionOf(GraphicalLayer layer, ISOCode.Language language)
        {
            // Описание только помогает выбрать слой, без него список тоже нужен.
            try
            {
                MultiLangString text = layer.Description;
                return text == null ? "" : text.GetStringToDisplay(language) ?? "";
            }
            catch (BaseException) { return ""; }
        }
    }
}
