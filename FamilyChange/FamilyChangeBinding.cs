using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Collections.ObjectModel;

namespace RevitApiOnline.FamilyChange
{
    [Transaction(TransactionMode.Manual)]
    public class FamilyChangeBinding : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;
            GridDataContext dataContext=new GridDataContext();
            dataContext.ObservableOriginFamily = new ObservableCollection<FamilyOrigin>();
            Categories category = doc.Settings.Categories;
            List<FamilyCategoryVM> listFamilyName=new List<FamilyCategoryVM>();
            foreach (Category cate in category)
            {
                if (cate.Id.Value == (long)BuiltInCategory.OST_PipeFitting||
                    cate.Id.Value == (long)BuiltInCategory.OST_MechanicalEquipment||
                    cate.Id.Value == (long)BuiltInCategory.OST_PipeAccessory)
                {
                    FamilyCategoryVM familyNameVM = new FamilyCategoryVM();
                    familyNameVM.Categoryname = cate.Name;      
                    familyNameVM.CategoryId = cate.Id;  
                    listFamilyName.Add(familyNameVM);       

                    
                }
                
            }
            FamilyChangeAppShow.ShowForm();
            FamilyChangeAppShow.formChangeType.comboboxFamilyCategory.ItemsSource = listFamilyName; 
            FamilyChangeAppShow.formChangeType.DataContext = dataContext;       








            return Result.Succeeded;
        }
    }
}
