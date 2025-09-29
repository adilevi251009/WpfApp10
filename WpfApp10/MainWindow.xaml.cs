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

namespace WpfApp10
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
        private void btnPlus_Click(object sender, RoutedEventArgs e)
        {
            double n1 = double.Parse(txtNum1.Text);
            double n2 = double.Parse(txtNum2.Text);
            lblResult.Content = (n1 + n2).ToString();
        }

        private void btnMinus_Click(object sender, RoutedEventArgs e)
        {
            double n1 = double.Parse(txtNum1.Text);
            double n2 = double.Parse(txtNum2.Text);
            lblResult.Content = (n1 - n2).ToString();
        }

        private void btnMultiply_Click(object sender, RoutedEventArgs e)
        {
            double n1 = double.Parse(txtNum1.Text);
            double n2 = double.Parse(txtNum2.Text);
            lblResult.Content = (n1 * n2).ToString();
        }

        private void btnDivide_Click(object sender, RoutedEventArgs e)
        {
            double n1 = double.Parse(txtNum1.Text);
            double n2 = double.Parse(txtNum2.Text);

            if (n2 == 0)
            {
                MessageBox.Show("אי אפשר לחלק באפס!");
            }
            else
            {
                lblResult.Content = (n1 / n2).ToString();
            }
        }
    }
}
