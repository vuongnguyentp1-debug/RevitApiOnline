using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.FamilyChange
{
    public class FamilyOrigin : INotifyPropertyChanged
    {
        private FamilyNameVM family;
        public FamilyNameVM Family
        {
            get { return family; }
            set { family = value; OnPropertyChanged(nameof(Family)); }
        }
        private List<FamilyNameVM> familes;
        public List<FamilyNameVM> Familes
        {
            get { return familes; }
            set { familes = value; OnPropertyChanged(nameof(Familes)); }
        }
      
        private List<TypeFamilyVM> listTypeName;
        public List<TypeFamilyVM> ListTypeName
        {
            get { return listTypeName; }
            set { listTypeName = value; OnPropertyChanged(nameof(ListTypeName)); }
        }
        private TypeFamilyVM originalType;
        public TypeFamilyVM OriginalType
        {
            get { return originalType; }
            set { originalType = value; OnPropertyChanged(nameof(OriginalType)); }
        }
        private TypeFamilyVM targetType;
        public TypeFamilyVM TargetType
        {
            get { return targetType; }
            set { targetType = value; OnPropertyChanged(nameof(TargetType)); }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] String propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
