using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project2
{
    public class GuiConsol
    {
        public void Run()
        {
            string answer = "run";
            while (true)
            {
                Program.Count();
                answer = Console.ReadLine();
                if (answer == "stop")
                    break;

            }
        }
    }
}
