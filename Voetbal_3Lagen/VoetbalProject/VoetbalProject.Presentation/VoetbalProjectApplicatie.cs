using VoetbalProject.Domain;

namespace VoetbalProject.Presentation
{
    public class VoetbalProjectApplicatie
    {
       // private readonly DomainManager _domainManager;
        public VoetbalProjectApplicatie (DomainManager domainManager)
        {
           // _domainManager = domainManager;
            UseDomainManager._manager = domainManager;
            SchermManager.OpenGroepenSchermStartUp();

        }

    }
}
