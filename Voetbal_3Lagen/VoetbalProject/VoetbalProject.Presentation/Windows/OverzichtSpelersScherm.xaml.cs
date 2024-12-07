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
    /// Interaction logic for OverzichtSpelersScherm.xaml
    /// </summary>
    /// 
    public partial class OverzichtSpelersScherm : Window
    {
        private Training _training;
        public OverzichtSpelersScherm(Training training)
        {
            InitializeComponent();
            _training = training;
            TrainingThemaTitel.Text = training.Thema;
            DatumText.Text = training.GeformatteerdeDatum;
            UpdateLists();
        }

        private void NavigateToNextWindow(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                SchermManager.NavigateToNextWindow(this, button.Tag as string);
            }
        }

        private void SelectionChangedListBox(object sender, SelectionChangedEventArgs e)
        {
            // Zorg ervoor dat de VerwijderButton alleen ingeschakeld is als een speler is geselecteerd in de PlayerList
            if (PlayerList.SelectedItem == null) // Geen selectie
            {
                VerwijderButton.IsEnabled = false;
            }
            else // Er is een selectie (speler)
            {
                VerwijderButton.IsEnabled = true;
            }
            AanwezigheidList.SelectedItem = null; // zorgt ervoor dat de AanwezigheidList geen selectie heeft
        }


        private void AanwezigheidList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Zorg ervoor dat de VerwijderButton altijd uitgeschakeld is bij selectie in AanwezigheidList
            VerwijderButton.IsEnabled = false;
            PlayerList.SelectedItem = null; // zorgt ervoor dat de AanwezigheidList geen selectie heeft
        }




        private void VerwijderButtonClicked(object sender, RoutedEventArgs e)
        {
            // Krijg de geselecteerde speler uit de PlayerList (dit is een Key-Value pair)
            if (PlayerList.SelectedItem is KeyValuePair<Speler, string> selectedItem)
            {
                Speler speler = selectedItem.Key;

                MessageBoxResult result = MessageBox.Show("Weet je zeker dat je deze speler wilt verwijderen?", "Verwijderen", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    UseDomainManager._manager.VerwijderSpelerUitTraining(_training, speler);
                    UpdateLists();
                }
            }
        }

        private void UpdateLists()
        {
            _training = UseDomainManager._manager.GetTrainingById(_training.Id);

            // Direct de Dictionary gebruiken als ItemsSource
            PlayerList.ItemsSource = _training.AanwezigHeden;
            AanwezigheidList.ItemsSource = _training.AanwezigHeden;
        }

        private void AanwezigheidList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (AanwezigheidList.SelectedItem is KeyValuePair<Speler, string> selectedItem)
            {
                Speler speler = selectedItem.Key;
                string oudeStatus = selectedItem.Value;
                AfwezigheidScherm afwezigheidScherm = new AfwezigheidScherm();
                bool? isGelukt = SchermManager.OpenAfwezigheidDialog(this, speler, afwezigheidScherm);

                if (isGelukt == true)
                {
                    UseDomainManager._manager.UpdateAanwezigheidStatus(speler, oudeStatus, afwezigheidScherm.AfwezigheidReden, _training);
                    UpdateLists();
                    this.Show();
                } else
                {
                    this.Show();
                }
            }
        }
    }
}
