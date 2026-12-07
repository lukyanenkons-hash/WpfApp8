using System.Windows;
using WpfApp8.Services;
using WpfApp8.ViewModels;

namespace WpfApp8.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var dialogs = new DialogService();
            var images = new ImageService();

            DataContext = new MainViewModel(dialogs, images);
        }
    }
}