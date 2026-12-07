using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using WpfApp8.Models;

namespace WpfApp8.Services
{
    public class ImageService : IImageService
    {
        public BitmapImage? LoadPreview(string? path, bool isAbsolute = false)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            string fullPath = isAbsolute
                ? path
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);

            if (!File.Exists(fullPath))
                return null;

            BitmapImage bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(fullPath, UriKind.Absolute);
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }

        public string? PickImage()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };
            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        public string? CopyToImages(string sourcePath)
        {
            if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
                return null;

            string imageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image");
            Directory.CreateDirectory(imageDir);

            string fileName = Path.GetFileName(sourcePath);
            string destPath = Path.Combine(imageDir, fileName);

            try
            {
                File.Copy(sourcePath, destPath, true);
                return "Image/" + fileName;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Debug.WriteLine($"Не удалось скопировать изображение: {ex.Message}");
                return null;
            }
        }

        public void DeleteIfUnused(string? relativePath, IEnumerable<Product>? otherProducts = null)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            if (relativePath.EndsWith("Default.png", StringComparison.OrdinalIgnoreCase))
                return;

            if (otherProducts != null &&
                otherProducts.Any(p => string.Equals(p.Image, relativePath, StringComparison.OrdinalIgnoreCase)))
                return;

            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            if (!File.Exists(fullPath))
                return;

            try
            {
                File.Delete(fullPath);
            }
            catch (IOException ex)
            {
                Debug.WriteLine($"Файл занят, не удалён: '{fullPath}': {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Debug.WriteLine($"Нет прав на удаление '{fullPath}': {ex.Message}");
            }
        }
    }
}