using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp2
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

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (ColorRectangle != null)
            {
                // ? означает,  что если RedSlider не null, то берём Value 
                // то есть GreenSlider еще не создан, когда мы здесь пытаемся взять его Value
                // ?? это что делать, если не null -> тогда берем значение 128
                byte r = (byte)(RedSlider?.Value ?? 128);
                byte g = (byte)(GreenSlider?.Value ?? 128);
                byte b = (byte)(BlueSlider?.Value ?? 128);

                if (RedValue != null)
                    RedValue.Text = r.ToString();
                if (GreenValue != null)
                    GreenValue.Text = g.ToString();
                if (BlueValue != null)
                    BlueValue.Text = g.ToString();
                Color color = Color.FromRgb(r, g, b);
                ColorRectangle.Fill = new SolidColorBrush(color) ; // Brushes.Red
            }
        }
    }
}
