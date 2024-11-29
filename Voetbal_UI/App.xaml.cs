using System.Configuration;
using System.Data;
using System.Windows;
using Voetbal_BL.Model;
using Voetbal_DL.Mappers;

namespace Voetbal_UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        GroepMapper _mapper;
        private void Application_Startup(object sender, StartupEventArgs e)
        {

            GroepenSelectieScherm GroepSelectieWindow = new GroepenSelectieScherm();
            GroepSelectieWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            GroepSelectieWindow.Show();

            /*
            _mapper = new GroepMapper();
            List<Groep> groepen = _mapper.GetGroepen();
            if (groepen.Count > 1) //open dit scherm indien er meer dan 1 groep
            {
                GroepenSelectieScherm schermGroepen = new GroepenSelectieScherm(); 
                schermGroepen.Show();
            }
            else //open dit scherm indier er minder dan 1 groep is
            {
                HomeWindow homewindow = new HomeWindow();
                homewindow.Show();
                SelectedGroupClass.CurrentGroup = groepen[0];
            }
            */
        }
    }
}
