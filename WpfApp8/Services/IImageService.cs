using System.Collections.Generic;
using System.Windows.Media.Imaging;
using WpfApp8.Models;

namespace WpfApp8.Services
{
    public interface IImageService
    {
        BitmapImage? LoadPreview(string? path, bool isAbsolute = false);

        string? PickImage();

        string? CopyToImages(string sourcePath);

        void DeleteIfUnused(string? relativePath, IEnumerable<Product>? otherProducts = null);
    }
}