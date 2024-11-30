using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoetbalProject.Domain.Models;

namespace VoetbalProject.Domain.Repositories
{
    public interface ITrainingRepository
    {
        void AddNewTraining(Training training);
        List<Training> GetAllTraining();
        List<Training> GetAllTrainingByGroup(Groep groep);
    }
}
