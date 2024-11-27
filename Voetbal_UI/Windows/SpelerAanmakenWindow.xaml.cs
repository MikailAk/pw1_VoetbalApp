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
using Voetbal_BL.Model;
using Voetbal_DL.Mappers;

namespace Voetbal_UI
{
    /// <summary>
    /// Interaction logic for SpelerAanmakenWindow.xaml
    /// </summary>
    public partial class SpelerAanmakenWindow : Window
    {
        SpelerMapper _spelerMapper = new SpelerMapper();
        public SpelerAanmakenWindow()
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
                _spelerMapper.AddNewPlayer(nieuweSpeler);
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
