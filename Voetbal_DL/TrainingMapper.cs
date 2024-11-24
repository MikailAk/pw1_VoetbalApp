using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voetbal_BL;

namespace Voetbal_DL
{
    public class TrainingMapper
    {
        public List<Training> GetAllTraining()
        {
            DateOnly datum1 = new DateOnly(2024, 1, 1);    // 1 januari 2024
            DateOnly datum2 = new DateOnly(2024, 3, 15);   // 15 maart 2024
            DateOnly datum3 = new DateOnly(2024, 6, 20);   // 20 juni 2024
            DateOnly datum4 = new DateOnly(2024, 8, 10);   // 10 augustus 2024
            DateOnly datum5 = new DateOnly(2024, 11, 24);  // 24 november 2024

            Thema thema1 = new("amonugus");
            Thema thema2 = new("ILikeMycheeseDrippyBruh");
            Thema thema3 = new("KFC");

            SpelerMapper spelerMapper = new SpelerMapper();
            List<Speler> spelers = spelerMapper.GetAllPlayer();

            Training training1 = new(datum1,thema1, spelers);
            Training training2 = new(datum2,thema2, spelers);
            Training training3 = new(datum3, thema1, spelers);
            Training training4 = new(datum4,thema3, spelers);
            Training training5 = new(datum5, thema2, spelers) ;

            List<Training> trainingList = new();
            trainingList.Add(training1);
            trainingList.Add(training2);
            trainingList.Add(training3);
            trainingList.Add(training4);
            trainingList.Add(training5);

            return trainingList;
        }
    }
}
