using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.DataGrid
{
    public class DataContextGrid : INotifyPropertyChanged
    {
        //Family Context
        public List<BeamFamilyVM> ListBeamFamily { get; set; }
        private BeamFamilyVM selectedfamily;
        public BeamFamilyVM Selectedfamily
        {
            get { return selectedfamily; }
            set { selectedfamily = value; OnPropertyChanged(nameof(Selectedfamily)); }
        }
        //FamilyType
        public List<FamilyType> ListType { get; set; }
        private FamilyType selectedType;
        public FamilyType SelectedType
        {
            get { return selectedType; }
            set { selectedType = value; OnPropertyChanged(nameof(SelectedType)); }
        }
        //Parameter
        public List<ParameterVM> ListPara { get; set; }
        private ParameterVM selectPara;
        public ParameterVM SelectPara
        {
            get { return selectPara; }
            set { selectPara = value; OnPropertyChanged(nameof(SelectPara)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] String propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
