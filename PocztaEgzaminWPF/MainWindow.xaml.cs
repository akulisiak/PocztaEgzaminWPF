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

namespace PocztaEgzaminWPF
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

        private void sprawdzButton_Click(object sender, RoutedEventArgs e)
        {
            if (pocztowkaRadio.IsChecked == true)
            {
                img.Source = new BitmapImage(new Uri("img/pocztowka.jpg", UriKind.Relative));
                cenaLabel.Content = "Cena: 1 zł";
            }
            else if (listRadio.IsChecked == true)
            {
                img.Source = new BitmapImage(new Uri("img/list.jpg", UriKind.Relative));
                cenaLabel.Content = "Cena: 1,5 zł";
            }
            else if (paczkaRadio.IsChecked == true)
            {
                img.Source = new BitmapImage(new Uri("img/paczka.jpg", UriKind.Relative));
                cenaLabel.Content = "Cena: 10 zł";
            }
        }

        private void zatwierdzButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(kodPocztowyText.Text, out _))
            {
                MessageBox.Show("Kod pocztowy powinien się składać z samych cyfr.");
            }
            else if (kodPocztowyText.Text.Length == 5)
            {
                MessageBox.Show("Dane przesyłki zostały wprowadzone.");
            }
            else if (kodPocztowyText.Text.Length != 5)
            {
                MessageBox.Show("Nieprawidłowa liczba cyfr w kodzie pocztowym.");
            }
        }
    }
}