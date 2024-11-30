using VoetbalProject.Domain.Models;
using VoetbalProject.Domain.Repositories;

namespace VoetbalProject.Domain
{
    public class DomainManager
    {
        private readonly IGroepRepository _groepRepository;
        private readonly ISpelerRepository _spelerRepository;
        private readonly ITrainingRepository _trainingRepository;

        public DomainManager (IGroepRepository groepRepository, ISpelerRepository spelerRepository, ITrainingRepository trainingRepository)
        {
            _groepRepository = groepRepository;
            _spelerRepository = spelerRepository;
            _trainingRepository = trainingRepository;
        }

        public List<Groep> GetAllGroepen()
        {
            return _groepRepository.GetGroepen();
        }

        public List<Speler> GetAllSpelersByGroep(Groep groep)
        {
            
            return _spelerRepository.GetAllPlayerByGroup(groep);
        }

        public List<Speler> GetAllPlayersByGroepString(string groepString)
        {
            return _spelerRepository.GetAllPlayerByGroupString(groepString);
        }

        public void AddNieuweSpeler(Speler speler)
        {
             _spelerRepository.AddNewPlayer(speler);
        }

        public List<Training> GetAlleTrainingen()
        {
            return _trainingRepository.GetAllTraining();
        }

        public void VoegNieuweTrainingToe(Training training)
        {
            _trainingRepository.AddNewTraining(training);
        }

        public List<Training> GetAlleTrainingenByGroep(Groep groep)
        {
            return _trainingRepository.GetAllTrainingByGroup(groep);
        }



    }
}
