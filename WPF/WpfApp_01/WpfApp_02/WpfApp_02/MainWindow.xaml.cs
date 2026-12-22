using System.Windows;
using System.Windows.Media;

namespace WpfApp_02
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int _counter = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            CircleRed.Fill = Brushes.Gray;
            CircleYellow.Fill = Brushes.Gray;
            CircleGreen.Fill = Brushes.Gray;

            switch (_counter)
            {
                case 0:
                    CircleRed.Fill = Brushes.Red;
                    break;
                case 1:
                    CircleYellow.Fill = Brushes.Yellow;
                    break;
                case 2:
                    CircleGreen.Fill = Brushes.Green;
                    break;
            }

            _counter = (_counter + 1) % 3;
        }
    }
}