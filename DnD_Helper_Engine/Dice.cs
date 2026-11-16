using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DnD_Helper_Engine
{
    public static class Dice
    {
        private static Random rng = new Random();

        public static int Roll(int sides)
        {
            return rng.Next(1, sides + 1);
        }

        public static int RollMany(int count, int sides)
        {
            int total = 0;

            for (int i = 0; i < count; i++)
                total += Roll(sides);

            return total;
        }
    }

}
