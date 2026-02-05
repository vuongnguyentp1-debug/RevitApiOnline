using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using Autodesk.Revit.DB;




namespace RevitApiLession
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument doc = commandData.Application.ActiveUIDocument;
            Document uiDoc = doc.Document;
            ICollection<ElementId> id = doc.Selection.GetElementIds();
            
            







            return Result.Succeeded;

        }
    }
}
