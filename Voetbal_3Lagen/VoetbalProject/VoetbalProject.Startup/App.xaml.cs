using System.Configuration;
using System.Data;
using System.Windows;
using VoetbalProject.Domain;
using VoetbalProject.Domain.Repositories;
using VoetbalProject.Persistence;
using VoetbalProject.Persistence.Mappers;
using VoetbalProject.Presentation;

namespace VoetbalProject.Startup
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application //test
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {

            //UseDomainManager._manager = 
            //Persistence Layer
            ISpelerRepository spelerRepository = new SpelerMapper();
            IGroepRepository groepRepository = new GroepMapper();
            ITrainingRepository trainingRepository = new TrainingMapper();
            IAanwezigheidRepository aanwezigheidRepository = new AanwezigheidMapper();


            //Domain Layer
            DomainManager domainManager = new(groepRepository,spelerRepository,trainingRepository,aanwezigheidRepository);

            //Presentation Layer
            VoetbalProjectApplicatie voetbalProjectApplicatie = new(domainManager);


        }
    }

}
