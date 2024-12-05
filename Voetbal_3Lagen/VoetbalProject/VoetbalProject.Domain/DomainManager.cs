using VoetbalProject.Domain.Models;
using VoetbalProject.Domain.Repositories;

namespace VoetbalProject.Domain
{
    public class DomainManager
    {
        private readonly IGroepRepository _groepRepository;
        private readonly ISpelerRepository _spelerRepository;
        private readonly ITrainingRepository _trainingRepository;
        private readonly IAanwezigheidRepository _aanwezigheidRepository;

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

        public void UpdateSpeler(long oldSpelerId, Speler newSpeler)
        {
            _spelerRepository.UpdateSpeler(oldSpelerId, newSpeler);
        }

        public void AddSpeler(Speler speler)
        {
             _spelerRepository.AddSpeler(speler);
        }

        public void VoegNieuweTrainingToe(Training training)
        {
            _trainingRepository.AddNewTraining(training);
        }

        public List<Training> GetAlleTrainingenByGroep(Groep groep)
        {
            return _trainingRepository.GetAllTrainingByGroup(groep);
        }
        
        public string Exporteer_NaarTextFile(Groep groep)
        {
            Dictionary<string, double> aanwezigheidPercentages = new();
            List<Speler> spelers = _spelerRepository.GetAllPlayerByGroup(groep);
            foreach (Speler speler in spelers)
            {

                double percentage =  _aanwezigheidRepository.GetPercentageBySpeler(speler);
                aanwezigheidPercentages.Add(speler.VolleNaam, percentage);
            }

            return aanwezigheidPercentages.First().Value.ToString();
        }
        
    }
}
