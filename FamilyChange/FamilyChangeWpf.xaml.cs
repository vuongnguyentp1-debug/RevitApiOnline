using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RevitApiOnline.FamilyChange
{
    /// <summary>
    /// Interaction logic for FamilyChangeWpf.xaml
    /// </summary>
    public partial class FamilyChangeWpf : Window
    {
        private ExternalEvent _externalCategory;
        private ExternalEvent _externalType;
        private ExternalEvent _externalChangeType;
        public FamilyChangeWpf(ExternalEvent externalCategory, ExternalEvent externalType, ExternalEvent externalChangeType)
        {
            InitializeComponent();
            _externalCategory = externalCategory;
            _externalType = externalType;
            _externalChangeType = externalChangeType;
        }



        private void familyCategorySelectionChange(object sender, SelectionChangedEventArgs e)
        {
            _externalCategory.Raise();
        }
        private void btnAdd(object sender, RoutedEventArgs e)
        {
            var dataContext = this.DataContext as GridDataContext;
            FamilyOrigin familyOrigin = new FamilyOrigin();
            familyOrigin.Familes = FamilyChangeAppShow.listFamilyVm;
            dataContext.ObservableOriginFamily.Add(familyOrigin);


        }

        private void btnOK(object sender, RoutedEventArgs e)
        {
            
        }

        private void comboboxFamilyChange(object sender, SelectionChangedEventArgs e)
        {
            _externalType.Raise();
        }

        private void btnClear(object sender, RoutedEventArgs e)
        {
            
        }
    }
}

