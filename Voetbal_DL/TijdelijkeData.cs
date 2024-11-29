using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Voetbal_BL.Model;

namespace Voetbal_DL
{
    internal static class TijdelijkeData
    {
        public static List<Training> trainingList = new();

        static List<Speler> spelerList1 = new();
        static List<Speler> spelerList2 = new();
        static List<Speler> spelerList3 = new();
        public static List<Groep> groepen = new List<Groep>();

        public static Groep U18 = new("U18", spelerList1);
        public static Groep U13 = new("U13", spelerList2);
        public static Groep U11 = new("U11", spelerList3);

        static TijdelijkeData()
        {
            //hier maak ik dummy data aan

            //U18
            Speler speler1 = new(1, "Shauni", "boy", 69);
            Speler speler2 = new(2, "Majdi", "Bajdi", 20);
            Speler speler3 = new(3, "Batman", "idk", 31);
            //U13
            Speler speler4 = new(4, "Peter", "Parker", 1);
            Speler speler5 = new(5, "Eren", "Yeager", 4);
            Speler speler6 = new(6, "Superman", "idk", 6);
            //U11
            Speler speler7 = new(7, "Erwin", "Smith", 64);
            Speler speler8 = new(8, "Pikachu", "Smith", 7);
            Speler speler9 = new(9, "Lufy", "Pirate", 84);

            spelerList1.Add(speler1);
            spelerList1.Add(speler2);
            spelerList1.Add(speler3);

            spelerList2.Add(speler4);
            spelerList2.Add(speler5);
            spelerList2.Add(speler6);

            spelerList3.Add(speler7);
            spelerList3.Add(speler8);
            spelerList3.Add(speler9);




         
            //trainingen
            DateOnly datum1 = new DateOnly(2024, 1, 1);    // 1 januari 2024
            DateOnly datum2 = new DateOnly(2024, 3, 15);   // 15 maart 2024
            DateOnly datum3 = new DateOnly(2024, 6, 20);   // 20 juni 2024
            DateOnly datum4 = new DateOnly(2024, 8, 10);   // 10 augustus 2024
            DateOnly datum5 = new DateOnly(2024, 11, 24);  // 24 november 2024

            Thema thema1 = new("verdedeging");
            Thema thema2 = new("aanval");
            Thema thema3 = new("those who know");

            groepen.Add(U18);
            groepen.Add(U13);
            groepen.Add(U11);


            // Aanwezigheden instellen voor trainingen
            /*
            Dictionary<Speler, string> aanwezigheden1 = new()
            {
                { speler1, "Aanwezig" },
                { speler2, "Afwezig" },
                { speler3, "Ongeoorloofd Afwezig" }
            };

            Dictionary<Speler, string> aanwezigheden2 = new()
            {
                { speler4, "Aanwezig" },
                { speler5, "Aanwezig" },
                { speler6, "Afwezig" }
            };

            Dictionary<Speler, string> aanwezigheden3 = new()
            {
                { speler7, "Aanwezig" },
                { speler8, "Afwezig" },
                { speler9, "Ongeoorloofd Afwezig" }
            };

            Dictionary<Speler, string> aanwezigheden4 = new()
            {
                { speler1, "Afwezig" },
                { speler4, "Aanwezig" },
                { speler7, "Aanwezig" }
            };

            Dictionary<Speler, string> aanwezigheden5 = new()
            {
                { speler2, "Aanwezig" },
                { speler5, "Afwezig" },
                { speler8, "Aanwezig" }
            };

            // Trainingen aanmaken
            Training training1 = new(1, datum1, thema1, aanwezigheden1);
            Training training2 = new(2, datum2, thema2, aanwezigheden2);
            Training training3 = new(3, datum3, thema1, aanwezigheden3);
            Training training4 = new(4, datum4, thema3, aanwezigheden4);
            Training training5 = new(5, datum5, thema2, aanwezigheden5);

            trainingList.Add(training1);
            trainingList.Add(training2);
            trainingList.Add(training3);
            trainingList.Add(training4);
            trainingList.Add(training5);
            */
        }


      

       


        public static void AddNewPlayer(Speler speler)
        {
            //Spelers.Add(speler);
        }

        public static void AddNewTraining(Training training)
        {
            trainingList.Add(training);
        }
    }
}
