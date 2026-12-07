using System.Windows;
using WpfApp8.ViewModels;
using WpfApp8.Views;

namespace WpfApp8.Services
{
    public class DialogService : IDialogService
    {
        public void Error(string message)
            => MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);

        public bool Confirm(string message)
            => MessageBox.Show(message, "Подтверждение",
                               MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        public bool? ShowDialog(Window window)
            => window.ShowDialog();

        public bool? ShowProductEdit(ProductEditViewModel vm)
        {
            var window = new ProductEditWindow(vm)
            {
                Owner = Application.Current.MainWindow
            };

            return window.ShowDialog();
        }
    }
}