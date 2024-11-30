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
    public partial class OverzichtSpelersScherm : Window
    {
        public OverzichtSpelersScherm(Dictionary<Speler, string> SpelerAanwezigheden)
        {
            InitializeComponent();
            List<Speler> spelerList = SpelerAanwezigheden.Keys.ToList();
            spelerlist.ItemsSource = SpelerAanwezigheden;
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
