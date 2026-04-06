using Eplan.EplApi.Base;
using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.E3D;
using Eplan.EplApi.DataModel.Graphics;
using Eplan.EplApi.EServices.Ged;
using System;
using System.Configuration;
using System.Linq;
using System.Windows.Forms;
//Вызывается из Action6 и устанавливает выноску в позицию, указанную пользователем
namespace Eplan.EplAddIn.CalloutsT
{
    public class Interaction1 : EplApi.EServices.Ged.Interaction
    {
        public override RequestCode OnStart(InteractionContext oContext)
        {
            //MessageBox.Show("Старт");
            Description = "Отменить графику выноски"; //Наименование действия для UndoStep, который генерируется автоматически перед выполнением OnSuccess
            //Загрузка переданных строковых данных из Action6 в локальные переменные и приведение их к нужным типам
            string sc = "";
            oContext.GetParameter("Scale", ref sc);
            double.TryParse(sc, out scale);
            //MessageBox.Show(ConfigurationManager.AppSettings["PropertyId"]);
            string FSize = "";
            oContext.GetParameter("FontSize", ref FSize);
            double.TryParse(FSize, out FontSize);
            TextsDistance = FontSize * 1.5;
            
            oContext.GetParameter("Layer", ref layer);

            oContext.GetParameter("PropertyName", ref PropertyName);

            string propID = "";
            oContext.GetParameter("PropertyID", ref propID);
            int.TryParse(propID, out PropertyID);
            
            // Вперёд к клику
            return RequestCode.Point;
        }
        public override RequestCode OnPoint(Position oPosition)
        {
            //Получение координат курсора после клика
            CursorPosition = oPosition.FinalPosition;
            return RequestCode.Success;
        }
        public override void OnSuccess(InteractionContext oContext)
        {
            //Проверка существования слоя для выносок
            GraphicalLayer targetLayer = ISelectedViewPart.Project.LayerTable.Layers
                    .FirstOrDefault(l => l.Name == layer);
            if (targetLayer == null)
            {
                new Decider().Decide(EnumDecisionType.eOkDecision, $"Слой '{layer}' не найден!", "Ошибка", EnumDecisionReturn.eOK, EnumDecisionReturn.eOK);
            }
            //Вычисление ширины выбранного элемента
            double ViewPartWidth = 0.0;
            foreach (Placement subPlacement in ISelectedViewPart.SubPlacements)
            {
                if (subPlacement.IsValid)
                {
                    PointD[] box = subPlacement.GetBoundingBox();
                    if (box != null && box.Length == 2)
                    {
                        if ((box[1].X - box[0].X) > ViewPartWidth) ViewPartWidth = box[1].X - box[0].X;
                    }
                }
            }
            //Вычисление относительных координат для установки текста выноски
            PointD ViewPartLocation = ISelectedViewPart.Location;
            PointD CalloutPosition = new PointD((CursorPosition.X - ViewPartLocation.X) / scale, (CursorPosition.Y - ViewPartLocation.Y + TextsDistance) / scale);
            ContextPropertyPlacement3D cpp3d = new ContextPropertyPlacement3D();
            AnyPropertyId propid;
            if (PropertyName != "")
            {
                propid = new AnyPropertyId(ISelectedViewPart.Project, PropertyName);
            }
            else
            {
                propid = new AnyPropertyId();
                propid = PropertyID;
            }
            cpp3d.Create(ISelectedViewPart, propid);
            cpp3d.Location = CalloutPosition;
            cpp3d.Height = FontSize / scale;
            cpp3d.Centered = PropertyPlacement.TextDockingStyle.FirstPropertyText;
            
            cpp3d.DockingDirection = TextBase.TextDockingDirection.DockToBottom;
            cpp3d.Rotation = 0;
            //Вычисление координат точек для графической части выноски
            double maxLength = ISelectedViewPart.PropertyPlacements.Last().GetDisplayString()
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)  // разделение по строкам
                .Max(line => line.Length);  // максимальная длина строки
            double lineLengh = Math.Ceiling(maxLength * FontSize * 0.7);
            PointD[] linePoints = new PointD[]
                        {
                            new PointD(50, 50),
                            new PointD(60, 50),
                            new PointD(80, 80),
                        };
            if (ViewPartLocation.X + ViewPartWidth * scale / 2 > CursorPosition.X)
            {
                cpp3d.Justification = TextBase.JustificationType.TopRight;
                linePoints[0].X = ViewPartLocation.X + CalloutPosition.X * scale - lineLengh;
                linePoints[0].Y = ViewPartLocation.Y + CalloutPosition.Y * scale - TextsDistance;
                linePoints[1].X = linePoints[0].X + lineLengh + 1;
                linePoints[1].Y = linePoints[0].Y;
            }
            else
            {
                cpp3d.Justification = TextBase.JustificationType.TopLeft;
                linePoints[0].X = ViewPartLocation.X + CalloutPosition.X * scale + lineLengh;
                linePoints[0].Y = ViewPartLocation.Y + CalloutPosition.Y * scale - TextsDistance;
                linePoints[1].X = linePoints[0].X - lineLengh - 1;
                linePoints[1].Y = linePoints[0].Y;
            }
            linePoints[2].X = ViewPartLocation.X + ViewPartWidth * scale / 2;
            linePoints[2].Y = ViewPartLocation.Y + 2;
            //Создаем полилинию
            PolyLine polyline = new PolyLine();
            polyline.Create(ISelectedViewPart.Page);
            polyline.Layer = targetLayer;
            polyline.SetPointAt(0, ref linePoints[0]);
            polyline.SetPointAt(1, ref linePoints[1]);
            polyline.SetPointAt(2, ref linePoints[2]);

            //Вычисление координат точек для дополнительной полочки
            double offsetY = TextsDistance; // мм вниз
            double offsetX = lineLengh; // мм влево
            int lineCount = ISelectedViewPart.PropertyPlacements.Last().GetDisplayString().ToString().Split(new[] { "\r\n", "\n" }, StringSplitOptions.None).Length;
            PointD point0 = new PointD(linePoints[1].X, linePoints[1].Y);
            PointD point1;
            PointD point2;
            for (int i = 1; i < lineCount; i++)
            {
                if (ViewPartLocation.X + ViewPartWidth * scale / 2 > CursorPosition.X)
                {
                    point1 = new PointD(point0.X, point0.Y - offsetY);
                    point2 = new PointD(point1.X - offsetX-1, point1.Y);
                }
                else
                {
                    point1 = new PointD(point0.X, point0.Y - offsetY);
                    point2 = new PointD(point1.X + offsetX+1, point1.Y);
                }
                //Создаём дополнительную полилинию: полочка вниз, влево
                PolyLine polyline2 = new PolyLine();
                polyline2.Create(ISelectedViewPart.Page);
                polyline2.Layer = targetLayer;
                polyline2.SetPointAt(0, ref point0);
                polyline2.SetPointAt(1, ref point1);
                polyline2.SetPointAt(2, ref point2);
                point0 = point1;
            }
        }
        public static ViewPart ISelectedViewPart;
        private double scale = 1.0;
        private double TextsDistance = 0.0;
        private double FontSize = 0.0;
        private string layer = "";
        private string PropertyName = "";
        private int PropertyID = 0;
        private PointD CursorPosition = new PointD(0, 0);
    }
}
