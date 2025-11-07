using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab10
{
    internal class Bird: ISound
    {
        public void MakeSound()
        {
            Console.WriteLine("чирик!");
        }
    }
}
