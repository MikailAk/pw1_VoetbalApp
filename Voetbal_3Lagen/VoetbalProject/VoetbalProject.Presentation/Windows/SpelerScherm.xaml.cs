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
            UpdateList();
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
                    UpdateList();
                    this.Show();
                } else
                {
                    this.Show();
                }
            }
        }

        private void VerwijderButton_Click(object sender, RoutedEventArgs e)
        {
            if (PlayerList.SelectedItem is Speler speler && PlayerList.SelectedItem != null)
            {
                MessageBoxResult result = MessageBox.Show("Weet je zeker dat je deze speler wilt verwijderen?", "Verwijderen", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    UseDomainManager._manager.DeleteSpeler(speler.Id);
                    UpdateList();
                }
            }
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

        private void UpdateList()
        {
            List<Speler> spelers = UseDomainManager._manager.GetAllSpelersByGroep(GeselecteerdeGroepClass.CurrentGroup);
            List<Speler> updatedAanwezigheidSpelers = UseDomainManager._manager.VulAanwezigheidsProcentIn(spelers);
            PlayerList.ItemsSource = updatedAanwezigheidSpelers;
            RugNummerList.ItemsSource = updatedAanwezigheidSpelers;
            AanwezigheidsProcentList.ItemsSource = updatedAanwezigheidSpelers;
        }
    }
}
