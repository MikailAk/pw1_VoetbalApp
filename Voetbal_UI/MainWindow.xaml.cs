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
using System.Windows.Threading;
using Voetbal_BL;
using Voetbal_DL;

namespace Voetbal_UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private SpelerMapper spelerMapper = new();
       
        string groepNaam = ""; //Voor als je terug wilt gaan naar de homewindow, gaat het de groepnaam terug nodig hebben.
        public MainWindow(string groep)
        {
            InitializeComponent();
            List<Speler> spelers = spelerMapper.GetAllPlayer();
            PlayerList.ItemsSource = spelers;
            groepNaam = groep; // Zie commentaar op lijn 24
        }

        // aanwezig komt autmatic op true dus de radio buttons die al op aanwezig stonden moeten niet geregistreerd worden
        private void AanwezigheidsRadioButtonClicked(object sender, RoutedEventArgs e) 
        {
            if (sender is RadioButton radioButton)
            {
                // Haal het Speler-object op uit de DataContext van de RadioButton (dataContext is voor het object uit de datatemplate te halen)
                if (radioButton != null && radioButton.DataContext is Speler speler)
                {
                    // Toon een MessageBox met de naam en status van de speler
                    string status = radioButton.Content.ToString();
                    MessageBox.Show($"Speler {speler.Voornaam} {speler.Achternaam} is {status.ToLower()}.");
                }
            }
        }

        private void SavePlayerAanwezighedenButton(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("lol");
        }
        internal void OpenWindowMetDatum(string metDatum)
            //momenteel een methode dat de datum aangeeft van de training
        {
            MessageBox.Show(metDatum);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
                if (sender is Button button )
                {
                HomeWindow homewindow = new HomeWindow(groepNaam);
                homewindow.Show();
                this.Close();
                }
            
        }
    }
}