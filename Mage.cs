using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab10
{
    internal class Mage : IUnit
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public Mage(string name)
        {
            Name = name;
            Health = 130;
        }
        public void Attack(IUnit target)
        {
            Console.WriteLine($"{Name} атакует заклинанием {target.Name}");
        }
    }
}
