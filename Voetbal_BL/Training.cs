using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voetbal_BL
{
    public class Training
    {
        public int Id { get; set; }
        public DateOnly TrainingDatum { get; set; }
        public Thema Thema { get; set; }
        public List<Speler> Spelers { get; set; }

        public Training(DateOnly trainingDatum, Thema thema, List<Speler> spelers)
        {
            TrainingDatum = trainingDatum;
            Thema = thema;
            Spelers = spelers;
        }
    }
}
