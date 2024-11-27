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
    /// Interaction logic for OverzichtWindow.xaml
    /// </summary>
    public partial class OverzichtWindow : Window
    {
        private TrainingMapper _trainingMapper = new TrainingMapper();
        private OverzichtSpelersWindow _overzichtSpelersWindow;
        public OverzichtWindow()
        {
            InitializeComponent();
            List<Training> trainingList = _trainingMapper.GetAllTraining();
            TrainingDataGrid.ItemsSource = trainingList;    
        }
        private void DoubleClickedTraining(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGrid dataGrid)
            {
                if (dataGrid.SelectedItem is Training training)
                {
                    _overzichtSpelersWindow = new(training.AanwezigHeden);
                    _overzichtSpelersWindow.Show();
                    this.Close();
                }
            }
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
