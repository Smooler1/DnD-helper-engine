using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DnD_Helper_Engine
{
    public class Character
    {
        public string charName { get; set; }
        public int HealthPoints { get; set; }
        public List<string> MajorCharacteristics { get; set; } = new List<string>();
        public List<string> MediumCharacteristics { get; set; } = new List<string>();
        public List<string> MinorCharacteristics { get; set; } = new List<string>();
        public List<string> StrongAbilities { get; set; } = new List<string>();
        public List<string> WeakAbilities { get; set; } = new List<string>();
        public Weapon EquippedWeapon { get; set; }
        public Armor EquippedArmor { get; set; }
        public int ToHitPenalty { get; set; } = 0;
        public int DamagePenalty { get; set; } = 0;
        public List<InventoryItem> charInventory { get; set; } = new List<InventoryItem>();

        public void ResetPenalties()
        {
            ToHitPenalty = 0;
            DamagePenalty = 0;
        }

        static public (int d1, int d2) DiceThrow()
        {
            Random random = new Random();

            int dice1 = random.Next(1,7);
            int dice2 = random.Next(1,7);

            int[] allDie = [dice1, dice2];

            return (allDie[0], allDie[1]);
        }

       

    }

    public static class CharRepository
    {
        public static List<Character> allCharacters = new List<Character>();
        private const int MaxCharacters = 10;
        private const string Path = "characters.json";

        public static void LoadCharacters()
        {
            string path = "characters.json";

            if (!File.Exists(path))
            {
                allCharacters = new List<Character>();
                return;
            }

            var options = new JsonSerializerOptions();
            options.Converters.Add(new WeaponJsonConverter());

            string json = File.ReadAllText(path);

            allCharacters = JsonSerializer.Deserialize<List<Character>>(json, options)
                             ?? new List<Character>();
        }


        public static bool AddCharacter(Character character)
        {
            if (allCharacters.Count >= MaxCharacters)
                return false;

            allCharacters.Add(character);
            SaveCharacters();
            return true;
        }

        public static void SaveCharacters()
        {
            string json = JsonSerializer.Serialize(allCharacters, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(Path, json);
        }
    }


}
