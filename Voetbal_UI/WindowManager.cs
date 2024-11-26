using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Voetbal_BL;
using Voetbal_UI.Windows;

namespace Voetbal_UI
{
    internal static class WindowManager
    {
        public static void GoToHomeWindow(Window currentWindow)
        {
            HomeWindow homeWindow = new HomeWindow();
            currentWindow.Close();
            homeWindow.Show();
            homeWindow.Left = currentWindow.Left;
            homeWindow.Top = currentWindow.Top;
        }

        public static void GoToOverzicht(Window currentWindow)
        {
            OverzichtWindow _overzichtwinow = new OverzichtWindow();
            currentWindow.Close();
            _overzichtwinow.Show();
            _overzichtwinow.Left = currentWindow.Left;
            _overzichtwinow.Top = currentWindow.Top;
        }

        public static void GoToSpelerWindow(Window currentWindow)
        {
            SpelerWindow spelerWindow = new SpelerWindow();
            currentWindow.Close();
            spelerWindow.Show();
            spelerWindow.Left = currentWindow.Left;
            spelerWindow.Top = currentWindow.Top;
        }

        public static void GoToGroepenSelectieScherm(Window currentWindow)
        {
            GroepenSelectieScherm groepenSelectieScherm = new GroepenSelectieScherm();
            currentWindow.Close();
            groepenSelectieScherm.Show();
            groepenSelectieScherm.Left = currentWindow.Left;
            groepenSelectieScherm.Top = currentWindow.Top;
        }

        public static void GoToDatumTrainingScherm(Window currentWindow)
        {
            DatumTrainingScherm datumTrainingScherm = new DatumTrainingScherm();
            currentWindow.Close();
            datumTrainingScherm.Show();
            datumTrainingScherm.Left = currentWindow.Left;
            datumTrainingScherm.Top = currentWindow.Top;
        }

        public static void GoToMainWindow(Window currentWindow,string formattedTime)
        {
            MainWindow mainWindow = new MainWindow(formattedTime);
            currentWindow.Close();
            mainWindow.Show();
            mainWindow.Left = currentWindow.Left;
            mainWindow.Top = currentWindow.Top;
        }

        public static bool? OpenAfwezigheidDialog(Window currentWindow, Speler speler)
        {
            AfwezigheidWindow afwezigheidWindow = new AfwezigheidWindow
            {
                Left = currentWindow.Left,
                Top = currentWindow.Top
            };

            afwezigheidWindow.SelectedPlayerText.Text = speler.ToString();
            currentWindow.Hide(); // Verberg de huidige window
            bool? result = afwezigheidWindow.ShowDialog();

            if (result != true)
            {
                currentWindow.Show(); // Laat de huidige window opnieuw zien als de dialoog wordt geannuleerd
            }

            return result; // Geeft true, false of null terug afhankelijk van de dialoogresultaat
        }
    }
}
