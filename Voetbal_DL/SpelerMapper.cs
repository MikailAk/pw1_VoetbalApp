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
        public List<Speler> Spelers = new();
        public static bool dummydataAdded = false;

        public List<Speler> GetAllPlayer()
        {
            return TijdelijkeData.Spelers;
        }

        public void AddNewPlayer(Speler speler)
        {
            TijdelijkeData.AddNewPlayer(speler);
        }  
    }
}
