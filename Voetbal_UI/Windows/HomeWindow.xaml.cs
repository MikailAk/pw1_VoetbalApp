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
using Voetbal_UI.Windows;

namespace Voetbal_UI
{
    /// <summary>
    /// Interaction logic for HomeWindow.xaml
    /// </summary>
    public partial class HomeWindow : Window
    {
        private GroepenSelectieScherm _groepenwindow = new();
        private DatumTrainingScherm _datumWindow;
        private OverzichtWindow _overzichtwinow;
        private SpelerAanmakenWindow _aanmaakSpeler;
        private SpelerWindow _spelerWindow;
        public HomeWindow()
        {
            InitializeComponent();
            groeplabel.Content = GroepenSelectieScherm._currentgroep;
        }
        //public HomeWindow(string groep, GroepenSelectieScherm groepenscherm)
        //{
        //    InitializeComponent();
        //    groeplabel.Content = groep;
        //    _groepenwindow = groepenscherm;
        //} Wordt momenteel nooit gebruikt
        private void OverzichtClick(object sender, RoutedEventArgs e)
        {
            _overzichtwinow = new OverzichtWindow();

            _overzichtwinow.Show();
            this.Close();
        }
        public void SpelerClick(object sender, RoutedEventArgs e)
        {
            _spelerWindow = new SpelerWindow();
            _spelerWindow.Show();
            this.Close();
        }

        private void GaTerugKnop_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                _groepenwindow.Show();
                this.Close();
            }
        }
        private void TrainingButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && groeplabel.Content != null)
            {
                _datumWindow = new DatumTrainingScherm();
                this.Close();
                _datumWindow.Show();
            }
        }
        private void CreateSpelerWindowOpenen(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && groeplabel.Content != null)
            {
                _aanmaakSpeler = new SpelerAanmakenWindow();
                this.Hide();
                _aanmaakSpeler.ShowDialog();
                this.Show();
            }
        }
    }
}
