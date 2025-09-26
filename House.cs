using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_6
{
    internal class House
    {
        public Basement basement = new Basement();
        public Door door = new Door();
        public Foof part = new Foof();
        public List<Walls> walls = new List<Walls>()
        {
            new Walls("Северная"),
            new Walls("Восточная"),
            new Walls("Южная"),
            new Walls("Западная")
        };
        public List<Window> windows = new List<Window>()
        {
            new Window("Окно на северной стене"),
            new Window("Окно на восточной стене"),
            new Window("Окно на южной стене"),
            new Window("Окно на западной стене")
        };
        public bool AllWallsBuild(List<Walls> walls)
        {
            foreach (var wall in walls)
            {
                if (!wall.FinishedPart)
                {
                    return false;
                }
            }
            return true;
        }
        public bool AllWindow(List<Window> windows)
        {
            foreach (var window in windows)
            {
                if (!window.FinishedPart)
                {
                    return false;
                }
            }
            return true;
        }

        public bool IsBuilt()
        { 
            if (basement.FinishedPart && AllWallsBuild(walls)&& AllWindow(windows)&& door.FinishedPart && part.FinishedPart)
                return true;
            else 
                return false;
        
        }

        public void PrintHouse()
        {
            if (IsBuilt())
            {
                Console.WriteLine(@"  
                                   /\
                                  /  \
                                 /    \
                                /      \
                               /        \
                              /          \
                             /\           \
                            /  \           \    
                           /    \           \
                          /______\          /|
                         / |    | \        / |
                        /  |    |  \      /  |
                       /   |____|   \    /   |
                      /              \  /    |
                     /________________\/  /| |
                     |                |  / | |
                     |                | /  | |
                     |                | |  / /
                     |                | | / /
                     |      ____      | |/ /
                     |     |    |     |   /
                     |     |    |     |  /
                     |     |o   |     | /
                     |_____|____|_____|/");
            }
            else
            { Console.WriteLine("Дом еще не построен!"); }
        }
    }
}
