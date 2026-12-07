using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;

namespace WpfApp8.Models
{
    public class Product : INotifyPropertyChanged
    {
        private static int _nextId = 1;
        private string _name = "";
        private decimal _price;
        private string _description = "";
        private int _count;
        private string _image = "Image/Default.png";

        public int Id { get; set; } = Interlocked.Increment(ref _nextId) - 1;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); OnPropertyChanged(nameof(PriceFormatted)); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); OnPropertyChanged(nameof(DescriptionFormatted)); }
        }

        public int Count
        {
            get => _count;
            set { _count = value; OnPropertyChanged(); OnPropertyChanged(nameof(CountFormatted)); }
        }

        public string Image
        {
            get => _image;
            set { _image = value; OnPropertyChanged(); }
        }

        public string PriceFormatted => $"Цена: {Price} Р";
        public string CountFormatted => $"Количество: {Count}";
        public string DescriptionFormatted => $"Описание: {Description}";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}