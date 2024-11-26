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
using Voetbal_UI.Windows;

namespace Voetbal_UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window 
    {
        private SpelerMapper spelerMapper = new();
        private AfwezigheidWindow _afwezigheidWindow;
        public MainWindow(string formattedTime)
        {
            InitializeComponent();
            List<Speler> spelers = spelerMapper.GetAllPlayer();
            PlayerList.ItemsSource = spelers;
            MessageBox.Show(formattedTime);
        }

        // aanwezig komt autmatic op true dus de radio buttons die al op aanwezig stonden moeten niet geregistreerd worden
        private void AanwezigheidsRadioButtonClicked(object sender, RoutedEventArgs e) 
        {
            if (sender is RadioButton radioButton)
            {
                // Haal het Speler-object op uit de DataContext van de RadioButton (dataContext is voor het object uit de datatemplate te halen)
                if (radioButton != null && radioButton.DataContext is Speler speler)
                {
                    
                    bool? result = WindowManager.OpenAfwezigheidDialog(this,speler);

                    if (result == true)
                    {
                        MessageBox.Show("goed zo meid");
                    } else
                    {
                        this.Show();
                        MessageBox.Show("niet goed zo meid");
                    }

                }
            }
        }
        private void SavePlayerAanwezighedenButton(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("lol");
        }
        private void HomeButtonClicked(object sender, RoutedEventArgs e)
            //go back to home window
        {
            WindowManager.GoToHomeWindow(this);
        }

        private void GotToSpelerWindow(object sender, RoutedEventArgs e)
        {
            WindowManager.GoToSpelerWindow(this);
        }

        private void GoToOverzicht(object sender, RoutedEventArgs e)
        {
            WindowManager.GoToOverzicht(this);
        }
    }
}