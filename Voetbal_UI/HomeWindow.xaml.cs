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
using Voetbal_BL;

namespace Voetbal_UI
{
    /// <summary>
    /// Interaction logic for HomeWindow.xaml
    /// </summary>
    public partial class HomeWindow : Window
    {
        private GroepenSelectieScherm _groepenwindow;
        public HomeWindow(string groep)
        {
            InitializeComponent();
            groeplabel.Content = groep;
        }

        private void TrainingButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && groeplabel.Content != null)
            {
                DatumTrainingScherm datumwindow = new DatumTrainingScherm(groeplabel.Content.ToString());
                this.Close();
                datumwindow.Show();
            }
        }

        private void GaTerugKnop_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                GroepenSelectieScherm selectiescherm = new GroepenSelectieScherm();
                selectiescherm.Show();
                this.Close();
            }
        }
    }
}
