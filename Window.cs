using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_6
{
    internal class Window:IPart
    {
        public string PartHouse => "Окно";

        public bool FinishedPart { get; set; } = false;

        public string window { get; set; }

        public Window(string window)
        {
            this.window = window;
        }

        public string Progress()
        {
            FinishedPart = true;            
            return $"Установлено: {window}";
        }
        public override string ToString()
        {
            return $"{window}";
        }

    }
}
