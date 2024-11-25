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

namespace Voetbal_UI.Windows
{
    /// <summary>
    /// Interaction logic for OverzichtSpelersWindow.xaml
    /// </summary>
    public partial class OverzichtSpelersWindow : Window
    {
        public OverzichtSpelersWindow(List<Speler> spelers)
        {
            InitializeComponent();

            SpelerDataGrid.ItemsSource = spelers;
        }

        private void GoToHomeWindow(object sender, RoutedEventArgs e)
        //go back to home window
        {
            if (sender is Button button)
            {
                HomeWindow homeWindow = new HomeWindow();
                this.Close();
                homeWindow.Show();
            }
        }
    }
}
