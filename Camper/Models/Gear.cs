using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Camper.Models
{
    public class Gear
    {
        public Gear() { }

        public int Id { get; set; }

        public short GearType { get; set; }

        public string GearName { get; set; }

        public decimal GearWeight { get; set; }
    }
}
