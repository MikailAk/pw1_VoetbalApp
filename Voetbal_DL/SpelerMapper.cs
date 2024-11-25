using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voetbal_BL;

namespace Voetbal_DL
{
    public class SpelerMapper
    {
        public Speler NieuweSpeler {  get; set; }
        public List<Speler> GetAllPlayer()
        {
            List<Speler> result = new List<Speler>();
            Speler speler1 = new(1, "Shauni", "boy", 69);
            Speler speler2 = new(2, "Majdi", "Bajdi", 20);
            Speler speler3 = new(3, "batman", "idk", 31);
            Speler speler4 = new(4, "Peter", "Parker", 1);
            Speler speler5 = new(5, "Eren", "Yeager", 4);
            Speler speler6 = new(6, "Superman", "idk", 6);
            Speler speler7 = new(7, "erwin", "smith", 64);
            Speler speler8 = new(8, "Pikachu", "smith", 7);
            Speler speler9 = new(9, "Lufy", "Pirate", 84);

            speler8.isAanwezig = false;

            result.Add(speler1);
            result.Add(speler2);
            result.Add(speler3);
            result.Add(speler4);
            result.Add(speler5);
            result.Add(speler6);
            result.Add(speler7);
            result.Add(speler8);
            result.Add(speler9);

            if (NieuweSpeler != null)
            {
                result.Add(NieuweSpeler);
            }

            return result;
        }
    }
}
