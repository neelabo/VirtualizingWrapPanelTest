using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VirtualizingWrapPanelTest
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            Items = Enumerable.Range(1, 1000).Select(i => new TestItem(i)).ToList();

            this.ListBox.Loaded += ListBox_Loaded;
        }

        private void ListBox_Loaded(object sender, RoutedEventArgs e)
        {
            this.ListBox.SelectedIndex = Items.Count - 1;
            this.ListBox.ScrollIntoView(this.ListBox.SelectedItem);
        }

        public List<TestItem> Items { get; set; }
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
                Debug.WriteLine($"> {Name}");
                return new SolidColorBrush(Color.FromArgb(0x20, 0x80, 0x20, 0x20));
            }
        }
    }
}