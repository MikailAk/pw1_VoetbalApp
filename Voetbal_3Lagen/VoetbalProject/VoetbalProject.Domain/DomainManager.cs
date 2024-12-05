using VoetbalProject.Domain.Models;
using VoetbalProject.Domain.Repositories;

namespace VoetbalProject.Domain
{
    public class DomainManager
    {
        private const double _heeftNooitGetraint = -1;
        private readonly IGroepRepository _groepRepository;
        private readonly ISpelerRepository _spelerRepository;
        private readonly ITrainingRepository _trainingRepository;
        private readonly IAanwezigheidRepository _aanwezigheidRepository;

        public DomainManager (IGroepRepository groepRepository, ISpelerRepository spelerRepository, ITrainingRepository trainingRepository, IAanwezigheidRepository aanwezigheidRepository)
        {
            _groepRepository = groepRepository;
            _spelerRepository = spelerRepository;
            _trainingRepository = trainingRepository;
            _aanwezigheidRepository = aanwezigheidRepository;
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
                if (percentage != _heeftNooitGetraint)
                {
                    aanwezigheidPercentages.Add(speler.VolleNaam, percentage);
                }
            }

            List<string> lines = new List<string>
            {
                "Naam;Percentage"
            };

            foreach (var aanwezigheidLine in aanwezigheidPercentages) {
                string line = $"{aanwezigheidLine.Key};{aanwezigheidLine.Value:F2}";
                lines.Add(line) ;
            }

            return string.Join("\n", lines);
        }
        
    }
}
