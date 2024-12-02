using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoetbalProject.Domain.Models
{
    public class Thema
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Thema(string name)
        {
            Name = name;
        }

        public Thema(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public override string? ToString()
        {
            return Name;
        }
    }
}
