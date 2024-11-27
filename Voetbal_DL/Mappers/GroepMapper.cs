using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voetbal_BL.Model;

namespace Voetbal_DL.Mappers
{
    public class GroepMapper
    {
        SpelerMapper _mapper = new SpelerMapper();
        public List<Groep> GetGroepen()
        //effe een methode voor een groep aan te maken
        {
            List<Speler> groep1 = _mapper.GetAllPlayer();
            List<Speler> groep2 = [
                new Speler(3, "Daniel", "Otter", 23),
                new Speler(7, "Sara", "Clarkson", 28),
                new Speler(15, "Ali", "Muhammed", 31)
            ];
            List<Speler> groep3 = [
                new Speler(3, "Who", "Cares", 23),
                new Speler(7, "Nobody", "Asked", 28),
                new Speler(15, "No", "Clue", 31)
            ];

            List<Groep> groepen = [
                new Groep("U18", groep1),
                new Groep("U13", groep2),
                new Groep("U11", groep3)
            ];
            groepen.Sort();
            return groepen;
        }
    }
}
