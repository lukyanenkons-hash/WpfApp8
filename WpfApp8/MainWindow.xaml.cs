using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp8
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Product> Products { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            Products = new ObservableCollection<Product>
            {
                new Product { Name = "Яблоки", Price = 370, Count = 140, Description = "Представляем вашему вниманию сочные и ароматные яблоки...", Image = "Image/apple.jpg" },
                new Product { Name = "Виноград", Price = 370, Count = 270, Description = "Зеленый", Image = "Image/grape.jpg" }
            };

            ProductListBox.ItemsSource = Products;
        }

        private void ProductListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = ProductListBox.SelectedItem != null;
            BtnDelete.IsEnabled = hasSelection;
            BtnEdit.IsEnabled = hasSelection;
        }

        private void BtnView_Click(object sender, RoutedEventArgs e) { }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var control = new ProductEditControl();
            var window = new Window
            {
                Title = "Добавление продукта",
                Content = control,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize
            };

            control.ProductSaved += (newProduct) =>
            {
                Products.Add(newProduct);
            };

            window.ShowDialog();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (ProductListBox.SelectedItem is Product selected)
            {
                var control = new ProductEditControl(selected);
                var window = new Window
                {
                    Title = "Изменение продукта",
                    Content = control,
                    SizeToContent = SizeToContent.WidthAndHeight,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = this,
                    ResizeMode = ResizeMode.NoResize
                };

                window.ShowDialog();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (ProductListBox.SelectedItem is Product selected)
            {
                var confirm = MessageBox.Show($"Удалить «{selected.Name}»?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm == MessageBoxResult.Yes)
                {
                    if (!string.IsNullOrEmpty(selected.Image) && !selected.Image.EndsWith("Default.png", StringComparison.OrdinalIgnoreCase))
                    {
                        string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, selected.Image);
                        if (File.Exists(fullPath))
                        {
                            try { File.Delete(fullPath); } catch { }
                        }
                    }

                    Products.Remove(selected);
                }
            }
        }
    }
}