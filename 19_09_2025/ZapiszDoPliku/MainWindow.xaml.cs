using Microsoft.Win32;
using System.IO;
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

namespace ZapiszDoPliku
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
            //Pobiera tekst z TextBox do zmiennej string
            string tekst = wpiszTekst.Text;
            //Zapisz tekst do pliku
            File.AppendAllText("log.txt", tekst);
            //Wyswietl powiadomienie o zapisaniu
            MessageBox.Show("Zapisano podany tekst do pliku o nazwie log.txt!");
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            // Tworzymy okno eksloratora plików aby wybrac plik
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                //Ustawienie aby pokazywało same pliki tekstowe .txt
                Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*"
            };
            
            if(openFileDialog.ShowDialog() == true)
            {
                //zmienna tekstowa przechowujaca zawartosc z wybranego pliku
                string fileContent = File.ReadAllText(openFileDialog.FileName);
                // Pobranie pełnej ścieżki pliku
                string sciezkaPliku = openFileDialog.FileName;
                // Wyciągnięcie samej nazwy pliku
                string nazwaPliku = System.IO.Path.GetFileName(sciezkaPliku);
                MessageBox.Show(fileContent, "Zawartość pliku: " + nazwaPliku);
            }


        }
    }
}