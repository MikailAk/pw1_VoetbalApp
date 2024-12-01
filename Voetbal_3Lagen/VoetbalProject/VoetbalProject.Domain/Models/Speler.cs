using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace VoetbalProject.Domain.Models
{
    public class Speler
    {
        public long Id { get; set; }
        public string Voornaam { get; set; }
        public string Achternaam { get; set; }
        public long RugNummer { get; set; }

        public Speler(long id, string voornaam, string achternaam, long rugNummer)
        {
            Id = id;
            Voornaam = voornaam;
            Achternaam = achternaam;
            RugNummer = rugNummer;
        }

        public override string? ToString()
        {
            return $"{Voornaam} {Achternaam}";
        }

        public override bool Equals(object? obj)
        {
            return obj is Speler speler &&
                   Voornaam == speler.Voornaam;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Voornaam);
        }
    }
}
