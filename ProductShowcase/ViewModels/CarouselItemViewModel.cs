using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ProductShowcase.Models;
using System;

namespace ProductShowcase.ViewModels
{
    public class CarouselItemViewModel(Product model) : ViewModelBase
    {
        public string Name { get; } = model.ProductName;
        public Bitmap Image { get; } = new Bitmap(AssetLoader.Open(new Uri($"avares://ProductShowcase/Assets/{model.ImageName}")));
    }
}
