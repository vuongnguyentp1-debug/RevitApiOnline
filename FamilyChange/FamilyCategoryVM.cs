using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.FamilyChange
{
    public  class FamilyCategoryVM
    {
        public string Categoryname { get; set; }    
        public ElementId CategoryId { get; set; }
    }
}
