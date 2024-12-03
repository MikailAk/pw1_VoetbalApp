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
    /// Interaction logic for DatumTrainingScherm.xaml
    /// </summary>
    public partial class DatumTrainingScherm : Window
    {
        public DatumTrainingScherm()
        {
            InitializeComponent();
            GroepNaam.Text = GeselecteerdeGroepClass.CurrentGroup.GroepNaam;
        }
        private void Calendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        //methode om de datum door tegeven aan de window met spelers & om het te openen
        {
            if (sender is Calendar calender)
            {
                DateTime? time = calender.SelectedDate;
                if (time != null)
                {
                    string formattedTime = time.Value.ToString("dd-MM-yyyy"); //formatteerd de string in dag/maand/jaar formaat
                    SchermManager.GoToThemaScherm(this, formattedTime);
                }
            }
        }
    }
}
