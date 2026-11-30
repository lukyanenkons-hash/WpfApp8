using Microsoft.Win32;
using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace WpfApp8
{
    public partial class ProductEditControl : UserControl
    {
        public event Action<Product>? ProductSaved;
        private Product? _editingProduct;
        private string? _selectedSourceFilePath;

        public ProductEditControl(Product? productToEdit = null)
        {
            InitializeComponent();
            _editingProduct = productToEdit;

            if (_editingProduct != null)
            {
                NameBox.Text = _editingProduct.Name;
                PriceBox.Text = _editingProduct.Price.ToString(CultureInfo.InvariantCulture);
                CountBox.Text = _editingProduct.Count.ToString();
                DescriptionBox.Text = _editingProduct.Description;
                ImagePathBox.Text = string.IsNullOrEmpty(_editingProduct.Image) ? "Image/Default.png" : _editingProduct.Image;
                LoadPreview(_editingProduct.Image);
            }
            else
            {
                LoadPreview("Image/Default.png");
            }
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };

            if (dialog.ShowDialog() == true)
            {
                _selectedSourceFilePath = dialog.FileName;
                LoadPreview(_selectedSourceFilePath, isAbsolute: true);
            }
        }

        private void LoadPreview(string path, bool isAbsolute = false)
        {
            string fullPath = isAbsolute ? path : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
            if (File.Exists(fullPath))
            {
                BitmapImage bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(fullPath, UriKind.Absolute);
                bmp.EndInit();
                PreviewImage.Source = bmp;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название продукта!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(PriceBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(CountBox.Text, out int count) || count < 0)
            {
                MessageBox.Show("Введите корректное количество!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(DescriptionBox.Text))
            {
                MessageBox.Show("Введите описание продукта!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string relativeImagePath = _editingProduct?.Image ?? "Image/Default.png";
            if (!string.IsNullOrEmpty(_selectedSourceFilePath))
            {
                string imageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image");
                Directory.CreateDirectory(imageDir);

                string fileName = Guid.NewGuid().ToString().Substring(0, 6) + "_" + Path.GetFileName(_selectedSourceFilePath);
                string destPath = Path.Combine(imageDir, fileName);

                File.Copy(_selectedSourceFilePath, destPath, true);
                relativeImagePath = "Image/" + fileName;
            }

            Product result = _editingProduct ?? new Product();
            result.Name = NameBox.Text.Trim();
            result.Price = price;
            result.Count = count;
            result.Description = DescriptionBox.Text.Trim();
            result.Image = relativeImagePath;

            ProductSaved?.Invoke(result);

            Window.GetWindow(this)?.Close();
        }
    }
}