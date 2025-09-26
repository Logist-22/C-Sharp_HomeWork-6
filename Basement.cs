using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HomeWork_6
{
    internal class Basement : IPart
    {
        public string PartHouse => "Фундамент";

        public bool FinishedPart { get; set; } = false;

        public string Progress()
        {
            FinishedPart = true;            
            return $"Построено: {PartHouse}";
        }                
    }
}
