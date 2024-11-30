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

namespace VoetbalProject.Presentation.Windows
{
    /// <summary>
    /// Interaction logic for AfwezigheidScherm.xaml
    /// </summary>
    public partial class AfwezigheidScherm : Window
    {
        public AfwezigheidScherm()
        {
            InitializeComponent();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            SaveButton.IsEnabled = true;
        }

        private void SaveButtonClicked(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }
    }
}
