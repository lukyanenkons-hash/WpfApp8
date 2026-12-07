using System.Windows;
using WpfApp8.ViewModels;

namespace WpfApp8.Views
{
    public partial class ProductEditWindow : Window
    {
        public ProductEditWindow(ProductEditViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;

            vm.CloseRequested += (ok) =>
            {
                DialogResult = ok;
            };
        }
    }
}