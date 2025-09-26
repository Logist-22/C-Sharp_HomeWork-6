using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HomeWork_6
{
    internal class Team
    {
       public bool build {  get; set; }
       public List<IWorker> workers=new List<IWorker>();       
        public Team()     
        {
            workers.Add(new TeamLeader("Сан Саныч"));
            workers.Add(new Worker("Джанговар"));
            workers.Add(new Worker("Эшон"));
            workers.Add(new Worker("Маллох"));
            workers.Add(new Worker("Арджуманд"));            
        }
        
        public List<string> Report = new List<string>();

        public void BuildHouse(House house)
        {
            if (!house.IsBuilt())
            {
                if (Report.Count == 0)
                {
                    Console.WriteLine("\tНачинаем строительство нового дома!");
                    Console.WriteLine(new string('-', 50));
                }
                Random random = new Random();
                int num = random.Next(1,workers.Count);
                if (!house.basement.FinishedPart)
                {
                    Console.WriteLine($"{workers[num]} начал строить: {house.basement.PartHouse}");
                    Thread.Sleep(1000);
                    Console.WriteLine($"{house.basement.Progress()}\n");
                    Report.Add(house.basement.Progress());
                    return;
                }
                for (int i = 0; i < house.walls.Count; i++)
                {
                    if (!house.walls[i].FinishedPart)
                    {
                        Console.WriteLine($"{workers[num]} начал строить: {house.walls[i]}");
                        Thread.Sleep(1000);
                        Console.WriteLine($"{house.walls[i].Progress()}\n");
                        Report.Add(house.walls[i].Progress());
                        return;
                    }
                }
                if (!house.part.FinishedPart)
                {
                    Console.WriteLine($"{workers[num]} начал монтировать: {house.part.PartHouse}");
                    Thread.Sleep(1000);
                    Console.WriteLine($"{house.part.Progress()}\n");
                    Report.Add(house.part.Progress());
                    return;
                }
                for (int i = 0; i < house.windows.Count; i++)
                {
                    if (!house.windows[i].FinishedPart)
                    {
                        Console.WriteLine($"{workers[num]} начал устанавливать: {house.windows[i]}");
                        Thread.Sleep(1000);
                        Console.WriteLine($"{house.windows[i].Progress()}\n");
                        Report.Add(house.windows[i].Progress());
                        return;
                    }
                }
                if (!house.door.FinishedPart)
                {
                    Console.WriteLine($"{workers[num]} начал устанавливать: {house.door.PartHouse}");
                    Thread.Sleep(1000);
                    Console.WriteLine($"{house.door.Progress()}\n");
                    Report.Add(house.door.Progress());
                    return;
                }
            }
            else
            {
                Console.WriteLine("\tДом полностью построен");
                Console.WriteLine(new string('-', 50));
                build = true;
            }
        }

    }
}
