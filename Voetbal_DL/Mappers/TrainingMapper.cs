using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voetbal_BL.Model;

namespace Voetbal_DL.Mappers
{
    public class TrainingMapper
    {
        public List<Training> GetAllTraining()
        {
            return TijdelijkeData.trainingList;
        }

        public void AddNewTraining(Training training)
        {
            TijdelijkeData.AddNewTraining(training);
        }

        public List<Training> GetAllTrainingByGroup(Groep groep)
        {
            // Filter de trainingList op basis van de groepnaam
            return TijdelijkeData.trainingList
                .Where(training => training.Groep.GroepNaam == groep.GroepNaam)
                .ToList();
        }
    }
}
