using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace EF_Homework_3
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Player> Players { get; set; } = new();
    }
}
