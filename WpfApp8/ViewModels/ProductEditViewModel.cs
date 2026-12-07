using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using WpfApp8.Commands;
using WpfApp8.Models;
using WpfApp8.Services;

namespace WpfApp8.ViewModels
{
    public class ProductEditViewModel : ViewModelBase
    {
        private readonly Product? _editing;
        private readonly IImageService _images;
        private readonly IDialogService _dialogs;
        private readonly IEnumerable<Product> _allProducts;
        private string? _pickedFile;

        private string _name = "";
        private string _priceText = "";
        private string _countText = "";
        private string _description = "";
        private string _imagePath = "Image/Default.png";
        private BitmapImage? _preview;

        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        public string PriceText
        {
            get => _priceText;
            set => Set(ref _priceText, value);
        }

        public string CountText
        {
            get => _countText;
            set => Set(ref _countText, value);
        }

        public string Description
        {
            get => _description;
            set => Set(ref _description, value);
        }

        public string ImagePath
        {
            get => _imagePath;
            set => Set(ref _imagePath, value);
        }

        public BitmapImage? PreviewImage
        {
            get => _preview;
            set => Set(ref _preview, value);
        }

        public Product? Result { get; private set; }

        public event Action<bool>? CloseRequested;

        public ICommand SelectImageCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ProductEditViewModel(Product? editing, IImageService images,
                                    IDialogService dialogs, IEnumerable<Product> allProducts)
        {
            _editing = editing;
            _images = images ?? throw new ArgumentNullException(nameof(images));
            _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
            _allProducts = allProducts ?? Array.Empty<Product>();

            if (editing != null)
            {
                Name = editing.Name;
                PriceText = editing.Price.ToString(CultureInfo.InvariantCulture);
                CountText = editing.Count.ToString();
                Description = editing.Description;
                ImagePath = string.IsNullOrEmpty(editing.Image) ? "Image/Default.png" : editing.Image;
            }

            PreviewImage = _images.LoadPreview(ImagePath);

            SelectImageCommand = new RelayCommand(_ => SelectImage());
            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => CloseRequested?.Invoke(false));
        }

        private void SelectImage()
        {
            var path = _images.PickImage();
            if (path == null) return;

            _pickedFile = path;
            PreviewImage = _images.LoadPreview(path, isAbsolute: true);
            ImagePath = path;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                _dialogs.Error("Введите название продукта!");
                return;
            }

            if (!decimal.TryParse((PriceText ?? "").Replace(',', '.'),
                                  NumberStyles.Any, CultureInfo.InvariantCulture, out var price)
                || price < 0)
            {
                _dialogs.Error("Введите корректную цену!");
                return;
            }

            if (!int.TryParse(CountText, out var count) || count < 0)
            {
                _dialogs.Error("Введите корректное количество!");
                return;
            }

            if (string.IsNullOrWhiteSpace(Description))
            {
                _dialogs.Error("Введите описание продукта!");
                return;
            }

            string finalImage = _editing?.Image ?? "Image/Default.png";
            string? oldImageToDelete = null;

            if (!string.IsNullOrEmpty(_pickedFile))
            {
                var newPath = _images.CopyToImages(_pickedFile);
                if (newPath == null)
                {
                    _dialogs.Error("Не удалось скопировать изображение.");
                    return;
                }

                if (_editing != null
                    && !string.IsNullOrEmpty(_editing.Image)
                    && !string.Equals(_editing.Image, newPath, StringComparison.OrdinalIgnoreCase))
                {
                    oldImageToDelete = _editing.Image;
                }

                finalImage = newPath;
            }

            var result = _editing ?? new Product();
            result.Name = Name.Trim();
            result.Price = price;
            result.Count = count;
            result.Description = Description.Trim();
            result.Image = finalImage;

            Result = result;

            if (oldImageToDelete != null)
                _images.DeleteIfUnused(oldImageToDelete, _allProducts);

            CloseRequested?.Invoke(true);
        }
    }
}