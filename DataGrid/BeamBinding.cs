using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.DataGrid
{
    [Transaction(TransactionMode.Manual)]
    public class BeamBinding : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiDoc = commandData.Application;
            Document doc = uiDoc.ActiveUIDocument.Document;
            var familyCollectiom = new FilteredElementCollector(doc).OfClass(typeof(Family)).
                Cast<Family>().Where(x => x.FamilyCategoryId.Value == (long)BuiltInCategory.OST_MechanicalEquipment).ToList();
            List<BeamFamilyVM> listFamily = new List<BeamFamilyVM>();
            List<DataContextGrid> listData = new List<DataContextGrid>();
            foreach (var family in familyCollectiom)
            {
                BeamFamilyVM beamFamilyVM = new BeamFamilyVM();
                beamFamilyVM.FamilyId = family.Id;
                beamFamilyVM.FamilyName = family.Name;
                listFamily.Add(beamFamilyVM);
            }
            foreach (var family in familyCollectiom)
            {
                DataContextGrid dataContextGrid = new DataContextGrid();
                dataContextGrid.ListBeamFamily = listFamily;
                listData.Add(dataContextGrid);
            }
            BeamAppShow.ShowForm();
            BeamAppShow.formAppShow.DataGrid.ItemsSource = listData;        
            






            return Result.Succeeded;
        }
    }
}
