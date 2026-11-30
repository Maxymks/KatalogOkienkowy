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

namespace KatalogOkienkowy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Produkt> produkty;
        public MainWindow()
        {
            InitializeComponent();

            //stwórz listę kilku produktów - części komputerowych
            produkty = new List<Produkt>
            {
                new Produkt("Procesor Intel Core i9", 1500.00, "Procesory", 10),
                new Produkt("Karta graficzna NVIDIA GeForce RTX 3080", 4000.00, "Karty graficzne", 5),
                new Produkt("Płyta główna ASUS ROG Strix Z590-E", 1200.00, "Płyty główne", 8),
                new Produkt("Pamięć RAM Corsair Vengeance LPX 16GB", 400.00, "Pamięci RAM", 20),
                new Produkt("Dysk SSD Samsung 970 EVO Plus 1TB", 600.00, "Dyski SSD", 15)
            };

            //EtykietaLiczbaProduktow.Text = $"Liczba produktów: {produkty.Count}";
            //EtykietaWartoscMagazynu.Text = $"Wartość magazynu: {Produkt.ObliczWartoscMagazynu(produkty):f2} zł";
            AktualizujStatystyki();
        }
        private void AktualizujStatystyki()
        {

            EtykietaLiczbaProduktow.Text = $"Liczba produktów: {produkty.Count}";
            EtykietaWartoscMagazynu.Text = $"Wartość magazynu: {Produkt.ObliczWartoscMagazynu(produkty):f2} zł";
        }
        private void PrzyciskZamknij_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void PrzyciskUsun_Click(object sender, RoutedEventArgs e)
        {

            if (produkty.Count > 0)
            {
                
                MessageBoxResult result = MessageBox.Show($"Czy na pewno chcesz usunąć produkt: {produkty[produkty.Count - 1].Nazwa}?", 
                    "Potwierdzenie usunięcia", 
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                produkty.RemoveAt(produkty.Count - 1); // usuń ostatni produkt z listy
                AktualizujStatystyki();
            }

            else
            {
                MessageBox.Show("Brak produktów do usunięcia.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                PrzyciskUsun.IsEnabled = false;
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //MessageBox.Show("Zamknąć katalog?", "Zamykanie katalogu", MessageBoxButton.YesNo, MessageBoxImage.Question);
            MessageBoxResult result = MessageBox.Show("Zamknąć katalog?", "Zamykanie katalogu",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No) {
                e.Cancel = true;
            }
        } 
    }
}