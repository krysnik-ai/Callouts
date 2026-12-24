using System;
using System.Globalization;
using System.Web.Script.Serialization;

namespace Eplan.EplAddIn.CalloutsT
{
    /// <summary>
    /// Чтение и запись файла настроек средствами .NET Framework: внешняя библиотека JSON не нужна,
    /// и add-in состоит из одной DLL.
    /// </summary>
    public static class SettingsJson
    {
        /// <summary>null, если файл пуст. Регистр букв в именах параметров не важен.</summary>
        public static TurboSettings Parse(string json)
        {
            return new JavaScriptSerializer().Deserialize<TurboSettings>(json);
        }

        /// <summary>По одному параметру в строке, чтобы файл было удобно править вручную.</summary>
        public static string Format(TurboSettings settings)
        {
            var serializer = new JavaScriptSerializer();
            string[] lines =
            {
                "  \"PropertyName\": " + serializer.Serialize(settings.PropertyName),
                "  \"PropertyId\": " + settings.PropertyId.ToString(CultureInfo.InvariantCulture),
                // В JSON дробная часть отделяется точкой, какой бы язык ни стоял в Windows.
                "  \"FontSize\": " + settings.FontSize.ToString("R", CultureInfo.InvariantCulture),
                "  \"Layer\": " + serializer.Serialize(settings.Layer)
            };
            return "{" + Environment.NewLine + string.Join("," + Environment.NewLine, lines) + Environment.NewLine + "}";
        }
    }
}
