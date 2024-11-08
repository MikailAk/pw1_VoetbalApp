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
    public partial class MainWindow : Window //testtt
    {
        private SpelerMapper spelerMapper = new();
        private AfwezigheidWindow _afwezigheidWindow;
        public MainWindow()
        {
            InitializeComponent();
            List<Speler> spelers = spelerMapper.GetAllPlayer();
            PlayerList.ItemsSource = spelers;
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
                    _afwezigheidWindow = new AfwezigheidWindow();
                    _afwezigheidWindow.SelectedPlayerText.Text = speler.ToString();

                    this.Hide();
                    bool? result = _afwezigheidWindow.ShowDialog();

                    if (result == true)
                    {
                        MessageBox.Show("goed zo meid");
                    } else
                    {
                        this.Show();
                    }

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

        private void HomeButtonClicked(object sender, RoutedEventArgs e)
            //go back to home window
        {
            if (sender is Button button)
            {
                HomeWindow homeWindow = new HomeWindow();
                this.Close();
                homeWindow.Show();
            }
        }
    }
}