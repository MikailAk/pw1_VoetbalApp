using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoetbalProject.Domain.Models;

namespace VoetbalProject.Domain.Repositories
{
    public interface IAanwezigheidRepository
    {
        void AddAanwezigheden(long trainingId, Dictionary<Speler, string> aanwezigheden);
        Dictionary<Speler, string> GetAanwezighedenByTrainingId(long trainingId);
        double GetPercentageBySpeler(Speler speler);
    }
}
