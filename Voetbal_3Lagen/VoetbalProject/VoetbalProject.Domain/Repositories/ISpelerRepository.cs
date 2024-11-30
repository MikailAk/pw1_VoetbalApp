using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoetbalProject.Domain.Models;

namespace VoetbalProject.Domain.Repositories
{
    public interface ISpelerRepository
    {
        void AddNewPlayer(Speler speler);
        List<Speler> GetAllPlayerByGroup(Groep group);
        List<Speler> GetAllPlayerByGroupString(string group);
    }
}
