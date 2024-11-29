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

namespace Voetbal_UI
{
    /// <summary>
    /// Interaction logic for GroepenSelectieScherm.xaml
    /// </summary>
    public partial class GroepenSelectieScherm : Window
    {
        GroepMapper _mapper = new GroepMapper();
        SpelerMapper _spelerMapper = new SpelerMapper();
        public GroepenSelectieScherm()
        {
            InitializeComponent();
            ListGroepen.ItemsSource = _mapper.GetGroepen(); //vul list in van groepen via de mapper
        }

        private void ListGroepen_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListBox list && list.SelectedItem != null)
            {
                string selectedGroupString = list.SelectedItem.ToString();
                Groep group = new(selectedGroupString, _spelerMapper.GetAllPlayerByGroupString(selectedGroupString));
                SelectedGroupClass.CurrentGroup = group;
                WindowManager.GoToHomeWindow(this);
            }
        }
    }
}
