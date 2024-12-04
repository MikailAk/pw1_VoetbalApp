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
        private string constante = "gast";
        public string Voornaam { get; set; }
        public string Achternaam { get; set; }
        public string VolleNaam => $"{Voornaam} {Achternaam}";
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
            const int maxLength = 18; // Maximale lengte voor de volledige naam

            string fullName = $"{Voornaam} {Achternaam}";

            if (fullName.Length > maxLength)
            {
                // Verkrijg de initialen van de achternaam
                string achternaamInitialen = string.Concat(Achternaam
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(word => word[0])); // Pak de eerste letter van elk woord

                // Verkort naar "Voornaam Initialen."
                return $"{Voornaam} {achternaamInitialen}.";
            }

            return fullName; // Volledige naam als deze binnen de limiet is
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
