using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;

namespace RevitApiOnline.DataGrid
{
    public class GetTypeHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            Document doc = app.ActiveUIDocument.Document;
            var form = BeamAppShow.formAppShow;
            var dataContext = form.DataContext as DataContextGrid;
           //var selected= form.DataGrid.SelectedItem as DataContextGrid;
          
            
        }

        public string GetName()
        {
            return "Handler";
        }
    }
}
