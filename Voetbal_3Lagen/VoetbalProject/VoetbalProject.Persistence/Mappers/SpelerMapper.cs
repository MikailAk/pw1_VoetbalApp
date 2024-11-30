using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoetbalProject.Domain.Models;
using VoetbalProject.Domain.Repositories;

namespace VoetbalProject.Persistence.Mappers
{
    public class SpelerMapper : ISpelerRepository
    {
        public List<Speler> Spelers = new();
        public static bool dummydataAdded = false;

        public List<Speler> GetAllPlayerByGroup(Groep group)
        {
            if (group.GroepNaam == "U18")
            {
                return TijdelijkeData.U18.Spelers;
            }
            else if (group.GroepNaam == "U13")
            {
                return TijdelijkeData.U13.Spelers;
            }
            else if (group.GroepNaam == "U11")
            {
                return TijdelijkeData.U11.Spelers;
            }
            throw new Exception("Group not found");
        }

        public List<Speler> GetAllPlayerByGroupString(string group)
        {
            if (group == "U18")
            {
                return TijdelijkeData.U18.Spelers;
            }
            else if (group == "U13")
            {
                return TijdelijkeData.U13.Spelers;
            }
            else if (group == "U11")
            {
                return TijdelijkeData.U11.Spelers;
            }
            throw new Exception("Group not found");
        }

        public void AddNewPlayer(Speler speler)
        {
            TijdelijkeData.AddNewPlayer(speler);
        }
    }
}
