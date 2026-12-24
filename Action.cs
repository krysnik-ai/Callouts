using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.E3D;
using Eplan.EplApi.DataModel.Graphics;
using Eplan.EplApi.HEServices;
using System;
using System.Linq;
using System.Windows.Forms;
//Выноски с указанием позиции
namespace Eplan.EplAddIn.CalloutsT
{
    public class Action : IEplAction
    {
        private TurboSettings _settings;
        public bool Execute(ActionCallingContext oActionCallingContext)
        {
            //   Получаем выделенный объект
            try
            {
                _settings = SettingsLoader.Load();
                Project proj = new SelectionSet().GetCurrentProject(false);
                if (proj == null) return false;
                Page pg = new SelectionSet().GetSelectedPages().FirstOrDefault();
                
                DMObjectsFinder oDMO = new DMObjectsFinder(proj);
                PlacementsFilter filter = new PlacementsFilter
                {
                    Page = pg
                };
                Placement[] PlacementsOnPage = oDMO.GetPlacements(filter);
                var ViewPlacementMap = PlacementsOnPage
                    .OfType<ViewPlacement>()
                    .SelectMany(vp => vp.SubPlacements
                       .OfType<ViewPart>()
                       .Select(vpPart => new { vpPart, vp }))
                    .ToDictionary(x => x.vpPart, x => x.vp);

                SelectionSet Set = new SelectionSet();
                if (Set.Selection.Count() == 0)
                {
                    new Decider().Decide(EnumDecisionType.eOkDecision, "Не выделен ни один объект!", "Ошибка", EnumDecisionReturn.eOK, EnumDecisionReturn.eOK);
                    return false;
                }
                foreach (StorableObject selObj in Set.Selection)
                {
                    if (selObj is ViewPart)
                    {
                        Interaction1.ISelectedViewPart = selObj as ViewPart;
                        PointD ViewPlacementLocation = new PointD(0.0, 0.0);
                        double ViewPlacementScale = 1.0;
                        double ViewPlacementHeight = 0;
                        double ViewPlacementWidth = 0;
                        ViewPlacement vp;
                        if (ViewPlacementMap.TryGetValue(Interaction1.ISelectedViewPart, out vp))
                        {
                            String str = vp.Properties.DMG_VIEWPLACEMENT_SCALE;
                            string[] parts = str.Split(':');
                            double first = double.Parse(parts[0]);
                            double second = double.Parse(parts[1]);
                            ViewPlacementScale = first / second;
                            ViewPlacementLocation = vp.Location;
                            ViewPlacementHeight = vp.Rectangle.Height;
                            ViewPlacementWidth = vp.Rectangle.Width;
                        }
                        string strAction = "XGedStartInteractionAction";
                        ActionManager oActionManager = new ActionManager();
                        Eplan.EplApi.ApplicationFramework.Action oAction = oActionManager.FindAction(strAction);
                        if (oAction != null)
                        {
                            ActionCallingContext oContext = new ActionCallingContext();
                            oContext.AddParameter("Name", "Interaction1");
                            oContext.AddParameter("Scale", ViewPlacementScale.ToString());
                            oContext.AddParameter("FontSize", _settings.FontSize.ToString());
                            oContext.AddParameter("Layer", _settings.Layer);
                            oContext.AddParameter("PropertyName", _settings.PropertyName);
                            oContext.AddParameter("PropertyID", _settings.PropertyId.ToString());
                            bool bRet = oAction.Execute(oContext);
                            return bRet;
                        }
                        else
                        {
                            new Decider().Decide(EnumDecisionType.eOkDecision, "Не удалось найти XGedStartInteractionAction", "Ошибка", EnumDecisionReturn.eOK, EnumDecisionReturn.eOK);
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                string message = "Ошибка: " + ex.Message + " в " + ex.Source;
                new Decider().Decide(EnumDecisionType.eOkDecision, message, "Ошибка", EnumDecisionReturn.eOK, EnumDecisionReturn.eOK);
                BaseException exc = new BaseException(message, MessageLevel.Error);
                exc.FixMessage();
                return false;
            }
        }
        public void GetActionProperties(ref ActionProperties actionProperties)
        {
            
        }
        public bool OnRegister(ref string Name, ref int Ordinal)
        {
            Name = "Callout";
            Ordinal = 20;
            return true;
        }
    }
}
