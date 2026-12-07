using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using WpfApp8.Commands;
using WpfApp8.Models;
using WpfApp8.Services;

namespace WpfApp8.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogs;
        private readonly IImageService _images;
        private Product? _selectedProduct;

        public ObservableCollection<Product> Products { get; } = new();

        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                if (Set(ref _selectedProduct, value))
                    RelayCommand.RaiseCanExecuteChanged(); // пересчитать доступность кнопок
            }
        }

        public ICommand ViewCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel(IDialogService dialogs, IImageService images)
        {
            _dialogs = dialogs;
            _images = images;

            // Стартовые данные — как было в конструкторе MainWindow
            Products.Add(new Product
            {
                Name = "Яблоки",
                Price = 370,
                Count = 140,
                Description = "Представляем вашему вниманию сочные и ароматные яблоки...",
                Image = "Image/apple.jpg"
            });
            Products.Add(new Product
            {
                Name = "Виноград",
                Price = 370,
                Count = 270,
                Description = "Зеленый",
                Image = "Image/grape.jpg"
            });

            ViewCommand = new RelayCommand(_ => { }, _ => SelectedProduct != null);
            AddCommand = new RelayCommand(_ => Add());
            EditCommand = new RelayCommand(_ => Edit(), _ => SelectedProduct != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedProduct != null);
        }

        private void Add()
        {
            var vm = new ProductEditViewModel(null, _images, _dialogs, Products);
            if (_dialogs.ShowProductEdit(vm) == true && vm.Result != null)
                Products.Add(vm.Result);
        }

        private void Edit()
        {
            if (SelectedProduct == null) return;

            var vm = new ProductEditViewModel(SelectedProduct, _images, _dialogs, Products);
            _dialogs.ShowProductEdit(vm);

            RelayCommand.RaiseCanExecuteChanged();
        }

        private void Delete()
        {
            if (SelectedProduct == null) return;

            if (!_dialogs.Confirm($"Удалить «{SelectedProduct.Name}»?"))
                return;

            // Не удаляем картинку, если на неё ссылается кто-то ещё
            var others = Products.Where(p => !ReferenceEquals(p, SelectedProduct)).ToList();
            _images.DeleteIfUnused(SelectedProduct.Image, others);

            Products.Remove(SelectedProduct);
        }
    }
}