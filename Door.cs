using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_6
{
    internal class Door : IPart
    {
        public string PartHouse => "Дверь";

        public bool FinishedPart { get; set; } = false;

        public string Progress()
        {
            FinishedPart = true;            
            return $"Установлено: {PartHouse}";
        }
    }
}
