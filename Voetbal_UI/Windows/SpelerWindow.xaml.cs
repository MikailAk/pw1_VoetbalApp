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
using Voetbal_DL.Mappers;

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

            SpelerDataGrid.ItemsSource = _spelerMapper.GetAllPlayerByGroup(SelectedGroupClass.CurrentGroup);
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
