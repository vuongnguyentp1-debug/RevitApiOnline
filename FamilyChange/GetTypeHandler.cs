using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.FamilyChange
{
    public class GetTypeHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            Document doc = app.ActiveUIDocument.Document;
            var form = FamilyChangeAppShow.formChangeType;
            var dataContext = form.DataContext as GridDataContext;
            var rowSelected = form.dataGridChangeType.SelectedItem as FamilyOrigin;
            FamilyNameVM familySelected = rowSelected.Family;
            Family family = doc.GetElement(familySelected.Id) as Family;
            List<TypeFamilyVM> listTypeVm = new List<TypeFamilyVM>();
            foreach (ElementId typeId in family.GetFamilySymbolIds())
            {
                FamilySymbol symbol = doc.GetElement(typeId) as FamilySymbol;
                TypeFamilyVM typeVM = new TypeFamilyVM();
                typeVM.TypeName = symbol.Name;
                typeVM.Id = symbol.Id;
                listTypeVm.Add(typeVM);
            }
            rowSelected.ListTypeName = listTypeVm;
        }
        public string GetName()
        {
            return "TypeHandler";
        }
    }
}
