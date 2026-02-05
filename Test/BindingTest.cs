using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.Test
{
    [Transaction(TransactionMode.Manual)]
    public class BindingTest : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;
            View view = doc.ActiveView;
            Reference listPick = uiDoc.Selection.PickObject(ObjectType.Element, "Pick Object");
            
            //foreach (Reference refPick in listPick)
            //{
            //    Element element = doc.GetElement(refPick);
            //    if (element != null)
            //    { 
                    
            //    }
            //}
            List<Connector> listConnect = new List<Connector>();
            return Result.Succeeded;
        }
        public static List<Connector> Connectors(Element element)
        {
            List<Connector> listConnect = new List<Connector>();
            if (element is MEPCurve mepCurve)
            {
                var conector = mepCurve.ConnectorManager.Connectors;
                foreach (Connector connector in conector)
                {
                    listConnect.Add(connector);
                }
            }
            return listConnect;


        }

    }
}
