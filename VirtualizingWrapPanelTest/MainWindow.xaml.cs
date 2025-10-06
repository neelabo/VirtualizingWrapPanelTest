using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace VirtualizingWrapPanelTest
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            Items = Enumerable.Range(1, 1000).Select(i => new TestItem(i)).ToList();
        }

        public List<TestItem> Items { get; set; }

        private async void TestButton_Click(object sender, RoutedEventArgs e)
        {
            // focus ListBox
            this.ListBox.Focus();
            await Task.Delay(100);

            // push End Key
            KeyboardSimulation.SendKeyboardInput(Key.End, true);
            await Task.Delay(100);

            // set window width to 600
            this.Width = 600;
            await Task.Delay(100);

            // set window width to 400
            this.Width = 400;
            await Task.Delay(100);

            // push Home Key
            KeyboardSimulation.SendKeyboardInput(Key.Home, true);
            await Task.Delay(100);

            // pubh End Key
            KeyboardSimulation.SendKeyboardInput(Key.End, true);
            await Task.Delay(100);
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