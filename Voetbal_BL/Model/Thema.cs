using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voetbal_BL.Model
{
    public class Thema
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Thema(string name)
        {
            Name = name;
        }

        public override string? ToString()
        {
            return Name;
        }
    }
}
