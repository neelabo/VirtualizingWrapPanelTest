using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace VirtualizingWrapPanelTest
{
    public partial class MainWindow : Window
    {
        private AutoScrollBar? _autoScrollBar;

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            Items = Enumerable.Range(1, 200).Select(i => new TestItem(i)).ToList();

            var timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(1000);
            timer.Tick += Timer_Tick;
            timer.IsEnabled = true;

            Loaded += MainWindow_Loaded;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            // check memory size
            var privateMemory = Process.GetCurrentProcess().PrivateMemorySize64 / 1024 / 1024;
            var gcTotlaMemory = GC.GetTotalMemory(false) / 1024 / 1024;

            this.HeapMemoryTextBlock.Text = $"Private Memory: {privateMemory} MB\nHeap Memory: {gcTotlaMemory} MB";
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            _autoScrollBar = new AutoScrollBar(this.ListBox);
        }

        public List<TestItem> Items { get; set; }

        private void GCButton_Click(object sender, RoutedEventArgs e)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        private void ScrollButton_Click(object sender, RoutedEventArgs e)
        {
            _autoScrollBar?.IsEnabled = this.ScrollButton.IsChecked ?? false;
        }
    }


    public class TestItem
    {
        public TestItem(int id)
        {
            Id = id;
            Name = $"Item {id}";
            DateTime = (new DateTime(2025, 1, 1) + TimeSpan.FromHours(id)).Date;
        }

        public int Id { get; }
        public string Name { get; }
        public DateTime DateTime { get; }

        public Brush ImageBrush
        {
            get
            {
                //Debug.WriteLine($"> {Name}");
                return new SolidColorBrush(Color.FromArgb(0x20, 0x80, 0x20, 0x20));
            }
        }
    }
}