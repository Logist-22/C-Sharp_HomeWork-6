using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_6
{
    internal class Foof : IPart
    {
        public string PartHouse => "Крыша";

        public bool FinishedPart { get; set; } = false;

        public string Progress()
        {
            FinishedPart = true;            
            return $"Смонтировано: {PartHouse}";
        }
    }
}
