using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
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

        public static int StatsDice(Character player)
        {
            Random rally = new Random();

            int dice1 = rally.Next(1, 3);
            int dice2 = rally.Next(1, 3);
            int dice3 = rally.Next(1, 3);
            if (player.MajorCharacteristics.Contains("Constitution") && player.StrongAbilities.Contains("Armor"))
            {
                int sumThree = dice1 + dice2 + dice3;
                return sumThree;

            }

            else if ((player.MajorCharacteristics.Contains("Constitution") && player.WeakAbilities.Contains("Armor")) ||
                (player.MinorCharacteristics.Contains("Constitution") && player.StrongAbilities.Contains("Armor")) ||
                (player.MediumCharacteristics.Contains("Constitution") && player.StrongAbilities.Contains("Armor")))
            {
                int sumTwo = dice1 + dice2;
                return sumTwo;
            }

            else
            {
                return dice1;
            }
        }

        // Now returns both the total and the individual rolls using a Tuple or custom object
        public static (int total, List<int> rolls) CalculateDamage(int dmgDiceCount, int dmgDiceSides, int armorDice, int StatsDice)
        {
            var dmgRolls = RollDice(dmgDiceCount, dmgDiceSides);
            int totalDamage = dmgRolls.Sum();

            int absorbed = 0;
            for (int i = 0; i < armorDice; i++)
            {
                if (rng.Next(1, 3) == 2)
                {
                    absorbed++;
                }
            }

            absorbed += StatsDice;

            int finalDamage = Math.Max(0, totalDamage - absorbed);
            return (finalDamage, dmgRolls);
        }
    }

}





    
