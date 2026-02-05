using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.DataGrid
{
    public class BeamFamilyVM
    {
        public string FamilyName { get; set; }  
        public ElementId FamilyId { get; set; }        
    }
    public class FamilyType
    {
        public string TypeName { get; set; }
        public ElementId TypeId { get; set; }    
    }
    public class ParameterVM
    {
        public string ParameterName { get; set; } 
        public ElementId ParameterId { get; set; }
    }
}
