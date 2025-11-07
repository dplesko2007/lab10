using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab10
{
    internal class Warrior : IUnit
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public Warrior(string name)
        {
            Name = name;
            Health = 150;
        }
        public void Attack(IUnit target)
        {
            Console.WriteLine($"{Name} рубит мечом {target.Name}");
        }
    }
}
