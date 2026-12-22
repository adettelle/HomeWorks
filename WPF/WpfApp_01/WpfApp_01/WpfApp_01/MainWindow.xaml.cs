using System.Windows;

namespace WpfApp_01
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(Counter.Text, out int currentValue))
            {
                currentValue++;
                Counter.Text = currentValue.ToString();
            }
        }
    }
}