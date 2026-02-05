using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;


namespace RevitApiOnline.FamilyChange
{
    public class FamilyCategoryHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            Document doc = app.ActiveUIDocument.Document;
            var form = FamilyChangeAppShow.formChangeType;
            var dataContext = form.DataContext as GridDataContext;
            FamilyCategoryVM familyCategorySelected = dataContext.FamilyCategory;
            var familes = new FilteredElementCollector(doc).OfClass(typeof(Family)).
                Cast<Family>().Where(x => x.FamilyCategory.Id == familyCategorySelected.CategoryId);
            List<FamilyNameVM> listFamily = new List<FamilyNameVM>();
            foreach (Family family in familes)
            {
                FamilyNameVM familyNameVM = new FamilyNameVM();
                familyNameVM.Name = family.Name;
                familyNameVM.Id = family.Id;
                listFamily.Add(familyNameVM);
            }
            FamilyChangeAppShow.listFamilyVm = listFamily;
            FamilyOrigin item1 = new FamilyOrigin();
            item1.Familes = listFamily;
            FamilyOrigin item2 = new FamilyOrigin();
            item2.Familes = listFamily;
            dataContext.ObservableOriginFamily.Add(item2);
            dataContext.ObservableOriginFamily.Add(item1);
        }
        public string GetName()
        {
            return "CategoryName";
        }
    }
}
