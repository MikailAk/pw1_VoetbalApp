using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VoetbalProject.Domain.Models;

namespace VoetbalProject.Presentation.Windows
{
    /// <summary>
    /// Interaction logic for SpelerAanmakenScherm.xaml
    /// </summary>
    public partial class SpelerAanmakenScherm : Window
    {
        public SpelerAanmakenScherm()
        {
            InitializeComponent();
        }
        private void CreateSpeler(object sender, RoutedEventArgs e)
        {
            string ingegevenVoornaam = IngegevenVoornaam.Text;
            string ingegevenAchternaam = IngegevenAchternaam.Text;
            int ingegevenRugnummer;

            if (!string.IsNullOrWhiteSpace(ingegevenVoornaam) && int.TryParse(IngegevenRugnummer.Text, out ingegevenRugnummer))
            {
                Speler nieuweSpeler = new Speler(-1, ingegevenVoornaam, ingegevenAchternaam, ingegevenRugnummer);
                UseDomainManager._manager.AddNieuweSpeler(nieuweSpeler);
                MessageBox.Show("Speler was aangemaakt", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Speler was niet aangemaakt wegens verkeerde data.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
