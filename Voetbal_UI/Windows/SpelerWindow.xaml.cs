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
using Voetbal_DL;

namespace Voetbal_UI.Windows
{
    /// <summary>
    /// Interaction logic for SpelerWindow.xaml
    /// </summary>
    public partial class SpelerWindow : Window
    {
        private SpelerMapper _spelerMapper;
        public SpelerWindow()
        {
            InitializeComponent();
            _spelerMapper = new SpelerMapper();

            spelers.ItemsSource = _spelerMapper.GetAllPlayer();
        }
    }
}
