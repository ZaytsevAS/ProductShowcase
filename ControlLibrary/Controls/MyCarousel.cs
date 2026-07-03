using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;

namespace ControlLibrary.Controls
{
    public class MyCarousel : SelectingItemsControl
    {
        private static readonly FuncTemplate<Panel?> DefaultPanel =
                new FuncTemplate<Panel?>(() => new Panel());

        public static readonly StyledProperty<IPageTransition?> PageTransitionProperty =
            AvaloniaProperty.Register<MyCarousel, IPageTransition?>(nameof(PageTransition));

        public static readonly StyledProperty<bool> IsLoopedProperty =
            AvaloniaProperty.Register<MyCarousel, bool>(nameof(IsLooped), defaultValue: false);

        static MyCarousel()
        {
            SelectionModeProperty.OverrideDefaultValue<MyCarousel>(SelectionMode.AlwaysSelected);
            ItemsPanelProperty.OverrideDefaultValue<MyCarousel>(DefaultPanel);
        }

        public IPageTransition? PageTransition
        {
            get => GetValue(PageTransitionProperty);
            set => SetValue(PageTransitionProperty, value);
        }
        public bool IsLooped
        {
            get => GetValue(IsLoopedProperty);
            set => SetValue(IsLoopedProperty, value);
        }

        public void Next()
        {
            if (ItemCount == 0)
                return;

            if (SelectedIndex < ItemCount - 1)
            {
                ++SelectedIndex;
            }
            else if (IsLooped)
            {
                SelectedIndex = 0;
            }
        }

        public void Previous()
        {
            if (ItemCount == 0)
                return;

            if (SelectedIndex > 0)
            {
                --SelectedIndex;
            }
            else if (IsLooped)
            {
                SelectedIndex = ItemCount - 1;
            }
        }

        protected override Type StyleKeyOverride => typeof(MyCarousel);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Handled) return;

            switch (e.Key)
            {
                case Key.Right:
                case Key.Down:
                    Next();
                    e.Handled = true;
                    break;
                case Key.Left:
                case Key.Up:
                    Previous();
                    e.Handled = true;
                    break;
                case Key.Home:
                    SelectedIndex = 0;
                    e.Handled = true;
                    break;
                case Key.End:
                    SelectedIndex = ItemCount - 1;
                    e.Handled = true;
                    break;
            }
        }
    }
}