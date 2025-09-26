using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_6
{
    internal class TeamLeader: IWorker
    {
        public string Name { get; set; }
        public string Post => "Бригадир";
        public TeamLeader(string Name)
        {
            this.Name = Name;
        }
        public override string ToString()
        {
            return $"{Post} {Name}";
        }
    }
}
