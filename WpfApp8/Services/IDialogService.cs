using System.Windows;
using WpfApp8.ViewModels;

namespace WpfApp8.Services
{
    public interface IDialogService
    {
        void Error(string message);

        bool Confirm(string message);

        bool? ShowDialog(Window window);

        bool? ShowProductEdit(ProductEditViewModel vm);
    }
}