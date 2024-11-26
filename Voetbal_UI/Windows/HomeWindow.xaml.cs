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
        private SpelerAanmakenWindow _aanmaakSpeler;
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
            WindowManager.GoToOverzicht(this);
        }
        public void GoToSpelerWindow(object sender, RoutedEventArgs e)
        {
            WindowManager.GoToSpelerWindow(this);
        }
        private void GaTerugKnop_Click(object sender, RoutedEventArgs e)
        {
            WindowManager.GoToGroepenSelectieScherm(this);
        }
        private void TrainingButton_Click(object sender, RoutedEventArgs e)
        {
            WindowManager.GoToDatumTrainingScherm(this);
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
