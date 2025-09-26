using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_6
{
    internal class Worker : IWorker
    {
        public string Name {  get; set; }

        public string Post => "Строитель";
        public Worker(string Name) 
        {
            this.Name = Name;
        }
        public override string ToString()
        {
            return $"{Post} {Name}";
        }
    }
}
