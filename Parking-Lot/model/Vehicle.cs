using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parking_Lot.model
{
    internal class Vehicle
    {
        public string dA { get; set; }
        public string type { get; set; }

        public string color { get; set; }

        public int slot { get; set; }

        public Vehicle(string dA, string type, string color)
        {
            this.dA = dA;
            this.type = type;
            this.color = color;
        }
    }
}
