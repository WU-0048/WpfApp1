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
        private void Button1_Click(object sender, RoutedEventArgs e)
        {

        }

        private void TextBox_Number_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button1_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private bool IsPrime(int p)
        {
            for(int i=2;i<p;i++)
            {
                if (p % i == 0) return false;
            }
            return true;
        }

        private void Button1_Click_2(object sender, RoutedEventArgs e)
        {
            // MessageBox.Show("Hello, World!");
            //int n=Convert.ToInt32(TextBox_Number.Text);
            //取介於1~n的質數
            int n;
            List<int> primes = new List<int>();

            if (!int.TryParse(TextBox_Number.Text, out n) || n < 2)
            {
                MessageBox.Show("輸入大於2的正整數", "輸入錯誤");
                return;
            }
            TextBox_Number.Clear();
            string OutputText = $"介於1~{n}的質數有：";

            for (int i = 2; i <= n; i++)
            {
                if (IsPrime(i)) primes.Add(i);
            }
            foreach (int p in primes)
            {
                OutputText += $"{p} ";
            }
            TextBox_Display.Text = OutputText;

        }
    }
}