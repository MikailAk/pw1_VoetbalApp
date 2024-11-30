using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoetbalProject.Domain.Models;
using VoetbalProject.Domain.Repositories;

namespace VoetbalProject.Persistence.Mappers
{
    public class GroepMapper : IGroepRepository
    {
        public List<Groep> GetGroepen()
        {
            return TijdelijkeData.groepen;
        }
    }
}
