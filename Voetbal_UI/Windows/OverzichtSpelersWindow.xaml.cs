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

namespace Voetbal_UI.Windows
{
    /// <summary>
    /// Interaction logic for OverzichtSpelersWindow.xaml
    /// </summary>
    public partial class OverzichtSpelersWindow : Window
    {
        public OverzichtSpelersWindow(Dictionary<Speler,string> SpelerAanwezigheden)
        {
            InitializeComponent();
            List<Speler> spelerList = SpelerAanwezigheden.Keys.ToList();    
            spelerlist.ItemsSource = SpelerAanwezigheden;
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
