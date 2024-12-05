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
    /// Interaction logic for SpelerScherm.xaml
    /// </summary>
    public partial class SpelerScherm : Window
    {
        public SpelerScherm()
        {
            InitializeComponent();

            List<Speler> spelers = UseDomainManager._manager.GetAllSpelersByGroep(GeselecteerdeGroepClass.CurrentGroup);
            PlayerList.ItemsSource = spelers;
            RugNummerList.ItemsSource = spelers;
        }

        private void NavigateToNextWindow(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                SchermManager.NavigateToNextWindow(this, button.Tag as string);
            }
        }

        private void BewerkButtonClicked(object sender, RoutedEventArgs e)
        {
            if (PlayerList.SelectedItem is Speler speler && PlayerList.SelectedItem != null)
            {
                bool? isGelukt = SchermManager.GoToSpelerBewerkenScherm(this, speler);

                if (isGelukt.Value) //value moet hier door de "?"
                {
                    PlayerList.ItemsSource = UseDomainManager._manager.GetAllSpelersByGroep(GeselecteerdeGroepClass.CurrentGroup); //refresh de playerlist
                    RugNummerList.ItemsSource = UseDomainManager._manager.GetAllSpelersByGroep(GeselecteerdeGroepClass.CurrentGroup);
                    this.Show();
                    MessageBox.Show("Speler aanpassen succesvol!");
                } else
                {
                    this.Show();
                }
            }
        }

        private void VerwijderButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SpelerListBoxSelected(object sender, SelectionChangedEventArgs e)
        {
            if (PlayerList.SelectedItem == null) // No one selected
            {
                BewerkButton.IsEnabled = false;
                VerwijderButton.IsEnabled = false;
            }
            else // Someone is selected
            {
                BewerkButton.IsEnabled = true;
                VerwijderButton.IsEnabled = true;
            }
        }
    }
}
