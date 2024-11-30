using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoetbalProject.Domain.Models
{
    public class Speler
    {
        public int Id { get; set; }
        public string Voornaam { get; set; }
        public string Achternaam { get; set; }
        public int RugNummer { get; set; }

        public Speler(int id, string voornaam, string achternaam, int rugNummer)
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
