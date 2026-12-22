using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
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

        // sender - это кнопка
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
            try
            {
                double num1 = Convert.ToDouble(Number1TextBox.Text);
                double num2 = Convert.ToDouble(Number2TextBox.Text);

                double result = 0;

                // явное приведение - небезопасно
                Button button = (Button)sender;

                switch (button.Content)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 == 0)
                        {
                            throw new InvalidOperationException("Zero devision");
                        }
                        result = num1 / num2;
                        break;
                }
                ResultText.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                ResultText.Text = ex.Message;
            }

        }
    }
}