using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace VirtualizingWrapPanelTest
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            Items = Enumerable.Range(1, 10000).Select(i => new TestItem(i)).ToList();

            // Monitor the ScrollChanged event of the ListBox's ScrollViewer
            this.ListBox.AddHandler(ScrollViewer.ScrollChangedEvent, new ScrollChangedEventHandler(ListBox_ScrollChanged));

            this.ListBox.SelectionChanged += ListBox_SelectionChanged;

        }



        public List<TestItem> Items { get; set; }
        
        private void ListBox_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            Debug.WriteLine($"VerticalOffset={e.VerticalOffset}, VerticalChange={e.VerticalChange}");
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Debug.WriteLine($"SelectedItem={this.ListBox.SelectedItem}");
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

        public override string ToString()
        {
            return Name;
        }
    }
}