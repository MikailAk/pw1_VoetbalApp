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
using Voetbal_BL;
using Voetbal_DL;

namespace Voetbal_UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SpelerMapper spelerMapper = new();
            List<Speler> spelers = spelerMapper.GetAllPlayer();
            PlayerRow.ItemsSource = spelers;
        }
    }
}