using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DnD_Helper_Engine
{
    public class Enemy
    {
        public string Name { get; set; }
        public int HealthPoints { get; set; }
        public int DamageDiceCount { get; set; }
        public int DamageDiceSides { get; set; }
        public int DefenseDice { get; set; }
        public bool IsBoss { get; set; } 
        public bool IsMiniBoss { get; set; }   
        public bool IsDead { get; set; }    

        static public (int d1, int d2) DiceThrow()
        {
            Random random = new Random();

            int dice1 = random.Next(1, 7);
            int dice2 = random.Next(1, 7);

            int[] allDie = [dice1, dice2];

            return (dice1, dice2);
        }
    }
}
