using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab10
{
    public class Arena
    {
        private List<IUnit> _units = new();
        public void AddUnit(IUnit unit)
        {
            _units.Add(unit);
        }
        public void StartBattle()
        {
            Console.WriteLine("Битва началась");
            foreach (var attscked in _units)
            {
                foreach (var defender in _units)
                {
                    if (attscked != defender)
                    {
                        attscked.Attack(defender);
                    }
                }
            }
        }
    }
}
