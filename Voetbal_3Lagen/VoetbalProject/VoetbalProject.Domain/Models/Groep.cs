using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoetbalProject.Domain.Models
{
    public class Groep : IComparable<Groep>
    {
        private string groepNaam;
        private List<Speler> _spelers;

        public string GroepNaam { get => groepNaam; set => groepNaam = value; }

        public List<Speler> Spelers { get => _spelers; set => _spelers = value; }

        public Groep(string groepNaam, List<Speler> spelers)
        {
            GroepNaam = groepNaam;
            Spelers = spelers;
        }

        public override string? ToString()
        {
            return GroepNaam;
        }
        public int CompareTo(Groep other)
        {
            return groepNaam.CompareTo(other.groepNaam); //compareToMethod
        }
    }
}
