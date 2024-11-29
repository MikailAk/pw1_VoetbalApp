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
using Voetbal_BL.Model;
using Voetbal_DL.Mappers;
using Voetbal_UI.Windows;

namespace Voetbal_UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window 
    {
        private SpelerMapper _spelerMapper = new();
        private AfwezigheidWindow _afwezigheidWindow;
        private Dictionary<Speler, string> _aanwezigheden = new();
        private DateOnly _trainingDatum;
        private TrainingMapper _trainingMapper;
        private Speler _selectedSpeler;
        public MainWindow(string formattedTime)
        {
            InitializeComponent();
            List<Speler> spelers = _spelerMapper.GetAllPlayerByGroup(SelectedGroupClass.CurrentGroup);
            _trainingMapper = new TrainingMapper();
            PlayerList.ItemsSource = spelers;
            _trainingDatum = DateOnly.FromDateTime(DateTime.Parse(formattedTime));
            DatumText.Text = formattedTime;
            GroupName.Text = SelectedGroupClass.CurrentGroup.GroepNaam;

            foreach (Speler speler in spelers)
            {
                _aanwezigheden[speler] = "Aanwezig"; // zet elke speler automatic op aanwezig
            }
        }


        private void AanwezigheidsWindowClicked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton radioButton)
            {
                // Haal het Speler-object op uit de DataContext van de RadioButton (dataContext is voor het object uit de datatemplate te halen)
                if (radioButton != null && radioButton.DataContext is Speler speler)
                {
                    if (_aanwezigheden.ContainsKey(speler))
                    {
                        _aanwezigheden[speler] = "Aanwezig"; // Speler aanwezig zetten
                    }

                }
            }
        }

        private void AfwezigheidsRadioButtonClicked(object sender, RoutedEventArgs e) 
        {
            if (sender is RadioButton radioButton)
            {
                // Haal het Speler-object op uit de DataContext van de RadioButton (dataContext is voor het object uit de datatemplate te halen)
                if (radioButton != null && radioButton.DataContext is Speler speler)
                {
                    _selectedSpeler = speler;
                    bool? SuccesfullyCLickedOnSave = WindowManager.OpenAfwezigheidDialog(this,speler);

                    if (SuccesfullyCLickedOnSave == true)
                    {
                        if (_aanwezigheden.ContainsKey(speler))
                        {
                            _aanwezigheden[speler] = "Afwezig"; // Speler afwezug zetten
                        }
                        this.Show();
                    } else
                    {
                        this.Show();
                        radioButton.IsChecked = false;
                    }

                }
            }
        }
        private void SavePlayerAanwezighedenButton(object sender, RoutedEventArgs e)
        {
            Thema thema = new("addedThema");
            Training training = new(1, _trainingDatum, thema, _aanwezigheden, SelectedGroupClass.CurrentGroup);
            _trainingMapper.AddNewTraining(training);
            WindowManager.GoToHomeWindow(this);
        }


        private void NavigateToNextWindow(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                WindowManager.NavigateToNextWindow(this, button.Tag as string);
            }
        }

    }
}