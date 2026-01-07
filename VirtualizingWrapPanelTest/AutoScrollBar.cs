using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace VirtualizingWrapPanelTest
{
    public class AutoScrollBar
    {
        private ScrollViewer _scrollViewer;
        private DispatcherTimer _timer;
        private int _scrollDirection = 1;
        private double _verticalOffset;
        private int _terminalCounter;

        public AutoScrollBar(FrameworkElement element)
        {
            if (element is ScrollViewer scrollViewer)
            {
                _scrollViewer = scrollViewer;
            }
            else
            {
                _scrollViewer = FindVisualChild<ScrollViewer>(element) ?? throw new InvalidOperationException("ScrollViewer not found.");
            }

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(10);
            _timer.Tick += Timer_Tick;
        }


        public bool IsEnabled
        {
            get { return _timer.IsEnabled; }
            set { _timer.IsEnabled = value; }
        }


        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (_verticalOffset == _scrollViewer.VerticalOffset)
            {
                _terminalCounter++;
                if (_terminalCounter >= 5)
                {
                    _scrollDirection *= -1;
                    _terminalCounter = 0;
                }
            }
            else
            {
                _terminalCounter = 0;
            }

            _verticalOffset = _scrollViewer.VerticalOffset;
            _scrollViewer.ScrollToVerticalOffset(_verticalOffset + 100 * _scrollDirection);
        }

        private static T? FindVisualChild<T>(DependencyObject? obj) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T) return (T)child;
                var childOfChild = FindVisualChild<T>(child);
                if (childOfChild != null) return childOfChild;
            }
            return null;
        }
    }
}