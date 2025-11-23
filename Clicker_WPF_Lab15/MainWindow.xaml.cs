using System.Diagnostics.Metrics;
using System.Text;
using System.Windows;
using System.Windows.Shapes;

namespace Clicker_WPF_Lab15
{
    public partial class MainWindow : Window
    {
        private int _counter = 0;
 

        public MainWindow()
        {
            InitializeComponent();
            UpdateCounterText();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _counter++;
            CounterText.Text = $"Счётчик: {_counter}";
        }
        private void Button_Reset(object sender, RoutedEventArgs e)
        {
            _counter = 0;
            CounterText.Text = $"Счётчик: {_counter}";
        }
        private void UpdateCounterText()
        {
            CounterText.Text = $"Счётчик: {_counter}";
        }
    }
}