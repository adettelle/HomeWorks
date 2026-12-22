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

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double currentLeft = 10;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void RunningText_MouseEnter(object sender, MouseEventArgs e)
        {
            RunningText.Opacity = 100;
        }

        private void RunningText_MouseLeave(object sender, MouseEventArgs e)
        {

        }

        private void MoveButton_Click(object sender, RoutedEventArgs e)
        {
            currentLeft += 10;
            if (currentLeft > MainGrid.ActualWidth - RunningText.ActualWidth)
                currentLeft = 10;
            RunningText.Margin = new Thickness(currentLeft, 10, 0, 0);
        }
    }
}