using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_6
{
    internal class Walls : IPart        //Стены, всего 4 шт
    {
        public string PartHouse => "Стена";

        public bool FinishedPart { get; set; } = false;

        public string wall { get; set; }

        public Walls(string wall)
        {
            this.wall = wall;
        }
        public string Progress()
        {
            FinishedPart = true;           
            return $"Построено: {wall} {PartHouse}";
        }
        public override string ToString()
        {
            return $"{wall} {PartHouse}";
        }
    }
}
