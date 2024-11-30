using VoetbalProject.Domain;

namespace VoetbalProject.Presentation
{
    public class VoetbalProjectApplicatie
    {
        public VoetbalProjectApplicatie (DomainManager domainManager)
        {
            UseDomainManager._manager = domainManager;
            SchermManager.OpenGroepenSchermStartUp();

        }

    }
}
