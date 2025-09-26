using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_6
{
    internal interface IPart
    {
        string PartHouse {  get; }

        bool FinishedPart { get; set; }

        string Progress();
    }
}
