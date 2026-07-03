using Avalonia.Animation;
using Avalonia.Threading;
using ProductShowcase.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductShowcase.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public MainWindowViewModel()
        {
            var models = new List<Product>
            {
                new("Ноутбук", "laptop.jpg"),
                new("Монітор", "monitor.jpg"),
                new("Клавіатура", "keyboard.jpg"),
                new("Миша", "mouse.jpg"),
                new("Навушники", "headphones.jpg")
            };

            _items = [.. models.Select(m => new CarouselItemViewModel(m))];
        }

        private readonly List<CarouselItemViewModel> _items;
        public List<CarouselItemViewModel> Items => _items;

        private int _selectedIndex;
        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set
            {
                _selectedIndex = value;
                OnPropertyChanged(nameof(SelectedIndex));
            }
        }

        private IPageTransition? _transition = new Rotate3DTransition(TimeSpan.FromSeconds(0.5), PageSlide.SlideAxis.Horizontal);
        public IPageTransition? Transition => _transition;

        public void AdditionalTask(bool isChecked)
        {
            if (isChecked)
                StartTimer();
            else
                StopTimer();
        }
        
        private readonly DispatcherTimer timer = new();

        private void StartTimer()
        {
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += Timer_Tick;
            timer.Start();
        }
        private void StopTimer()
        {
            if (timer.IsEnabled)
                timer.Stop();
        }

        void Timer_Tick(object? sender, EventArgs e)
        {
            SelectedIndex = SelectedIndex + 1;
        }
    }
}
