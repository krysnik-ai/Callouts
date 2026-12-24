using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eplan.EplAddIn.CalloutsT
{
    public class TurboSettings
    {
        [DisplayName("Имя свойства")]
        [Description("Например: Turbo.Function.NumPos1")]
        public string PropertyName { get; set; }
        
        [DisplayName("ID свойства")]
        [Description("Числовой идентификатор свойства EPLAN. Не используется, если введено имя свойства")]
        public int PropertyId { get; set; }
        
        [DisplayName("Размер шрифта (мм)")]
        [Description("Размер текста в миллиметрах")]
        public double FontSize { get; set; }
        
        [DisplayName("Слой")]
        [Description("Имя слоя, куда попадут выноски. Впишите его или выберите из слоёв открытого проекта кнопкой со стрелкой")]
        [Editor(typeof(LayerEditor), typeof(UITypeEditor))]
        public string Layer { get; set; }
       

        public static TurboSettings GetDefault()
        {
            return new TurboSettings
            {
                PropertyName = "",
                PropertyId = 20008,
                FontSize = 2.5,
                Layer = "EPLAN100"
            };
        }
    }
}
