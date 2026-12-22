using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp_03
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Random _random = new Random();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            MoveButtonRandomly();
        }
        private void MoveButtonRandomly()
        {
            double maxX = MainCanvas.ActualWidth - Button.ActualWidth;
            double maxY = MainCanvas.ActualHeight - Button.ActualHeight;

            // Защита от отрицательных значений, если окно сильно сжали
            if (maxX <= 0 || maxY <= 0) return;

            double newX = _random.NextDouble() * maxY;
            double newY = _random.NextDouble() * maxY;

            Canvas.SetLeft(Button, newX);
            Canvas.SetTop(Button, newY);
        }
    }
}