using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DnD_Helper_Engine
{
    public static class CombatSystem
    {
        private static Random rng = new Random();

        // Returns the list of individual die results
        public static List<int> RollDice(int count, int sides)
        {
            List<int> rolls = new List<int>();
            for (int i = 0; i < count; i++)
                rolls.Add(rng.Next(1, sides + 1));
            return rolls;
        }

        // Now returns both the total and the individual rolls using a Tuple or custom object
        public static (int total, List<int> rolls) CalculateDamage(int dmgDiceCount, int dmgDiceSides, int armorDice)
        {
            var dmgRolls = RollDice(dmgDiceCount, dmgDiceSides);
            int totalDamage = dmgRolls.Sum();

            int absorbed = 0;
            for (int i = 0; i < armorDice; i++)
            {
                if (rng.Next(1, 3) == 2) absorbed++;
            }

            int finalDamage = Math.Max(0, totalDamage - absorbed);
            return (finalDamage, dmgRolls);
        }
    }

}





    
