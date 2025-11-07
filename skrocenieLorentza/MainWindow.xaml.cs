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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace skrocenieLorentza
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

        private void buttonWynik_Click(object sender, RoutedEventArgs e)
        {
            float podanaPred = float.Parse(predkosc.Text);
            float roznicaPred = float.Parse(predkosc2.Text);
            float dlugoscPodana = float.Parse(dlugosc.Text);

            float predkoscSwiatla = 300000;

            float v = podanaPred + roznicaPred;

            if (v >= predkoscSwiatla)
            {
                wynik.Text = "Prędkość większa lub równa prędkości światła!";
                wynik2.Text = "";
            }
            else if (v < 0)
            {
                wynik.Text = "Prędkość nie może być ujemna!";
                wynik2.Text = "";
            }
            else
            {
                double dlugosc = Math.Sqrt(1 - Math.Pow(v / predkoscSwiatla, 2));
                double dlugoscSkrocona = dlugoscPodana - dlugosc;

                wynik.Text = "zostało: \n"+dlugosc.ToString()+"\nmetr(ów)";
                wynik2.Text = "skrócono o: \n"+dlugoscSkrocona.ToString() + "\nmetr(ów)";

                

            }




        }

    }
}