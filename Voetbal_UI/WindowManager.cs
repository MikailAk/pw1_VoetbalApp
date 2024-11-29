using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Voetbal_BL.Model;
using Voetbal_UI.Windows;

namespace Voetbal_UI
{
    internal static class WindowManager
    {

        public static void NavigateToNextWindow(Window currentWindow, string windowToNavigtateTo)
        {
            switch (windowToNavigtateTo)
            {
                case "HomeWindow":
                    GoToHomeWindow(currentWindow);
                    break;
                case "OverzichtWindow":
                    GoToOverzicht(currentWindow);
                    break;
                case "SpelerWindow":
                    GoToSpelerWindow(currentWindow);
                    break;
                case "GroepWindow":
                    GoToGroepenSelectieScherm(currentWindow);
                    break;
                case "CreateSpelerWindow":
                    GoToSpelerAanmakenWindow(currentWindow);
                    break;
                case "TrainingWindow":
                    GoToDatumTrainingScherm(currentWindow);
                    break;
                case "nog niks":
                    Console.WriteLine("nog niks!");
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Ongeldige window");
            }
        }
        public static void GoToHomeWindow(Window currentWindow)
        {
            HomeWindow homeWindow = new HomeWindow();
            homeWindow.Left = currentWindow.Left;
            homeWindow.Top = currentWindow.Top;
            homeWindow.Show();
            currentWindow.Close();
        }

        public static void GoToOverzicht(Window currentWindow)
        {
            OverzichtWindow _overzichtwinow = new OverzichtWindow();
            _overzichtwinow.Left = currentWindow.Left;
            _overzichtwinow.Top = currentWindow.Top;
            _overzichtwinow.Show();
            currentWindow.Close();
        }

        public static void GoToSpelerWindow(Window currentWindow)
        {
            SpelerWindow spelerWindow = new SpelerWindow();
            spelerWindow.Left = currentWindow.Left;
            spelerWindow.Top = currentWindow.Top;
            spelerWindow.Show();
            currentWindow.Close();
        }

        public static void GoToGroepenSelectieScherm(Window currentWindow)
        {
            GroepenSelectieScherm groepenSelectieScherm = new GroepenSelectieScherm();
            groepenSelectieScherm.Left = currentWindow.Left;
            groepenSelectieScherm.Top = currentWindow.Top;
            groepenSelectieScherm.Show();
            currentWindow.Close();
        }

        public static void GoToDatumTrainingScherm(Window currentWindow)
        {
            DatumTrainingScherm datumTrainingScherm = new DatumTrainingScherm();
            datumTrainingScherm.Left = currentWindow.Left;
            datumTrainingScherm.Top = currentWindow.Top;
            datumTrainingScherm.Show();
            currentWindow.Close();
        }

        public static void GoToMainWindow(Window currentWindow,string formattedTime)
        {
            MainWindow mainWindow = new MainWindow(formattedTime);
            mainWindow.Left = currentWindow.Left;
            mainWindow.Top = currentWindow.Top;
            mainWindow.Show();
            currentWindow.Close();
        }

        public static void GoToOverzichtSpelersWindow(Window currentWindow, Dictionary<Speler, string> SpelerAanwezigheden)
        {
            OverzichtSpelersWindow overzichtSpelersWindow = new OverzichtSpelersWindow(SpelerAanwezigheden);
            overzichtSpelersWindow.Left = currentWindow.Left;
            overzichtSpelersWindow.Top = currentWindow.Top;
            overzichtSpelersWindow.Show();
            currentWindow.Close();
        }

        public static bool? GoToSpelerAanmakenWindow(Window currentWindow)
        {
            SpelerAanmakenWindow afwezigheidWindow = new SpelerAanmakenWindow
            {
                Left = currentWindow.Left,
                Top = currentWindow.Top
            };

            currentWindow.Hide(); // Verberg de huidige window
            bool? result = afwezigheidWindow.ShowDialog();

            if (result != true)
            {
                currentWindow.Show(); // Laat de huidige window opnieuw zien als de dialoog wordt geannuleerd
            }

            return result; // Geeft true, false of null terug afhankelijk van de dialoogresultaat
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
