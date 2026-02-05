using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.FamilyChange
{
    public static class FamilyChangeAppShow
    {
        public static FamilyChangeWpf formChangeType;
        public static List<FamilyNameVM> listFamilyVm;
        public static void ShowForm()
        {
            FamilyCategoryHandler familyCategoryHandler = new FamilyCategoryHandler();
            ExternalEvent externalCategory = ExternalEvent.Create(familyCategoryHandler);

            GetTypeHandler getTypeHandler = new GetTypeHandler();
            ExternalEvent externalType = ExternalEvent.Create(getTypeHandler);

            ChangeTypeHandler changeTypeHandler = new ChangeTypeHandler();
            ExternalEvent externalChangeType = ExternalEvent.Create(changeTypeHandler);

            formChangeType = new FamilyChangeWpf(externalCategory, externalType, externalChangeType);
            
            formChangeType.Show();
        }
    }
}
