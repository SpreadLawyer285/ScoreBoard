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

namespace ScoreBoard
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Rogzites[] adatok = new Rogzites[10];

        public MainWindow()
        {
            InitializeComponent();
            for (int i = 0; i < adatok.Length; i++)
            {
                adatok[i] = new Rogzites("Még nincs helyezett", 0);
            }
            ScoreBoard.ItemsSource = adatok;
        }


        private void Button_OnClick(object sender, RoutedEventArgs e)
        {

            bool good = true;

            if (Nev.Text == "" || Pontszam.Text == "")
            {
                MessageBox.Show("Töltse ki megfelelően a bekért adatok helyét.");
                good = false;
            }

            if (good)
            {
                string ujNev = Nev.Text;
                int ujPont = Convert.ToInt32(Pontszam.Text);

                for (int i = 0; i < adatok.Length; i++)
                {
                    if(ujNev == adatok[i].Nev && ujPont > adatok[i].Pontszam)
                    {
                        adatok[i].Pontszam = ujPont;
                        break;
                    }
                    else if (ujPont > adatok[i].Pontszam)
                    {
                        for (int j = adatok.Length - 1; j > i; j--)
                        {
                            adatok[j] = adatok[j - 1];
                        }

                        adatok[i] = new Rogzites(Nev.Text, ujPont);
                        break;
                    }
                }
            }

            ScoreBoard.ItemsSource = null;
            ScoreBoard.ItemsSource = adatok;
        }
    }
}