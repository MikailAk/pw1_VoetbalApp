using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voetbal_BL
{
    public class Speler
    {
        public int Id { get; set; }
        public string Voornaam { get; set; }
        public string Achternaam { get; set; }
        public int RugNummer { get; set; }
        public bool Aanwezig {  get; set; }
        public bool Afwezig { get; set; }

        public Speler(int id, string voornaam, string achternaam, int rugNummer)
        {
            Id = id;
            Voornaam = voornaam;
            Achternaam = achternaam;
            RugNummer = rugNummer;
            Aanwezig = true;
            Afwezig = false;
        }

        public override string? ToString()
        {
            return $"{Voornaam} {Achternaam}";
        }
    }
}
