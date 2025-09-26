




using HomeWork_6;

internal class Program
{
    static void Main(string[] args)
    {
        House house = new House();
        Team team = new Team();
        int i = 1;
        while (!team.build)
        {            
            team.BuildHouse(house);
            i++;
            if (i%3 == 0)
            {
                Console.WriteLine(new string('-', 50));
                Console.WriteLine($"{team.workers[0]} отчитывается о проделанной работе");
                Console.WriteLine("\n\t\tОТЧЕТ");
                Console.WriteLine(new string('-', 50));
                List<string> strings = team.Report;
                foreach (string s in strings)
                {
                    Console.WriteLine(s);
                }
                Console.WriteLine(new string('-', 50));
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();               
                Console.WriteLine();
            }
        }
        house.PrintHouse();
    }
}