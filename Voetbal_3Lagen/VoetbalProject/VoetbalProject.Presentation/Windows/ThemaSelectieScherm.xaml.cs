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
    /// Interaction logic for ThemaSelectieScherm.xaml
    /// </summary>
    public partial class ThemaSelectieScherm : Window
    {
        private string _formattedTime;
        private Button _previousButton;
        private string _thema;
        public ThemaSelectieScherm(string formattedTime)
        {
            InitializeComponent();
            _formattedTime = formattedTime;
            DatumText.Text = formattedTime;
            GroupName.Text = GeselecteerdeGroepClass.CurrentGroup.GroepNaam;
        }

        private void NavigateToNextWindow(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                SchermManager.NavigateToNextWindow(this, button.Tag as string);
            }
        }

        private void ThemaButtonClicked(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                ChangeButtonStyle(button);
                button.Background = Brushes.SpringGreen;
                _previousButton = button;

                _thema = button.Content.ToString();
                OtherTextBox.Text = "";
                VolgendeButton.IsEnabled = true;
            }
        }

        private void UserSelectesTextBox(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                ChangeButtonStyle(null); 
                _thema = textBox.Text;
                VolgendeButton.IsEnabled = false;
            }
        }

        private void CheckOfUserInputNietLeegIs(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                if (textBox.Text.Length > 0)
                {
                    VolgendeButton.IsEnabled = true;
                }
                else
                {
                    VolgendeButton.IsEnabled = false;
                }
            }
        }

        private void ChangeButtonStyle(Button button)
        {
            if (_previousButton != null)
            {
                if (_previousButton.Content.ToString() == "Geen thema")
                {
                    _previousButton.Background = Brushes.Gray;
                }
                else
                {
                    _previousButton.Background = Brushes.ForestGreen;
                }
            }
        }
    }
}
