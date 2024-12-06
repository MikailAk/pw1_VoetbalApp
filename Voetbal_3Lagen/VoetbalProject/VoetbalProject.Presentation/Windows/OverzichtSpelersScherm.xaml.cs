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

    /*
     * "Als trainer wil ik een eenvoudig overzicht hebben van de gegeven trainingen.Het overzicht moet bestaan uit de datum, 
     * aantal spelers aanwezig en het eventuele thema van de training."
     */
    public partial class OverzichtSpelersScherm : Window
    {
        public OverzichtSpelersScherm(Training training)
        {
            InitializeComponent();
            List<Speler> spelerList = training.AanwezigHeden.Keys.ToList();
            List<string> aanwezigheidList = training.AanwezigHeden.Values.ToList();
            PlayerList.ItemsSource = spelerList;
            AanwezigheidList.ItemsSource = aanwezigheidList;
            TrainingThemaTitel.Text = training.Thema;
            DatumText.Text = training.GeformatteerdeDatum;
        }

        private void NavigateToNextWindow(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                SchermManager.NavigateToNextWindow(this, button.Tag as string);
            }
        }
    }
}
