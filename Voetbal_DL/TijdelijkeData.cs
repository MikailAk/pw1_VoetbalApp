using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Voetbal_BL;

namespace Voetbal_DL
{
    internal static class TijdelijkeData
    {
        public static List<Speler> Spelers = new();

        static TijdelijkeData()
        {
            Speler speler1 = new(1, "Shauni", "boy", 69);
            Speler speler2 = new(2, "Majdi", "Bajdi", 20);
            Speler speler3 = new(3, "Batman", "idk", 31);
            Speler speler4 = new(4, "Peter", "Parker", 1);
            Speler speler5 = new(5, "Eren", "Yeager", 4);
            Speler speler6 = new(6, "Superman", "idk", 6);
            Speler speler7 = new(7, "Erwin", "Smith", 64);
            Speler speler8 = new(8, "Pikachu", "Smith", 7) { isAanwezig = false };
            Speler speler9 = new(9, "Lufy", "Pirate", 84);

            Spelers.Add(speler1);
            Spelers.Add(speler2);
            Spelers.Add(speler3);
            Spelers.Add(speler4);
            Spelers.Add(speler5);
            Spelers.Add(speler6);
            Spelers.Add(speler7);
            Spelers.Add(speler8);
            Spelers.Add(speler9);
        }

        public static void AddNewPlayer(Speler speler)
        {
            Spelers.Add(speler);
        }
    }
}
