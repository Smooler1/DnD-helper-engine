using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Formats.Asn1.AsnWriter;

namespace DnD_Helper_Engine
{

    public partial class BattleForm : Form
    {

        public bool FightActive;

        public bool IsPerilous;

        private Character player;
        public Enemy PHenemy = new Enemy();
        public BattleForm(Character createdCharacter)
        {
            InitializeComponent();
            player = createdCharacter;
        }

        public class RollOutcome
        {
            public int Ones { get; set; }
            public int Successes { get; set; }
            public bool IsPerilous { get; set; }         //i forgot i added these ahead of time, probably gotta use em
            public int DamageDiceLost { get; set; }
        }


        private static RollOutcome CountSpecificNumbers((int d1, int d2) rolls)
        {
            var outcome = new RollOutcome();

            if (rolls.d1 >= 5) outcome.Successes++;
            else if (rolls.d1 == 1) outcome.Ones++;

            if (rolls.d2 >= 5) outcome.Successes++;
            else if (rolls.d2 == 1) outcome.Ones++;

            return outcome;
        }

        private void BattleForm_Load(object sender, EventArgs e)
        {

            player.charInventory.Add(ItemRepository.AllInventoryItems[0]);

            Player_attack_btn.Visible = false;
            Enemy_attack_btn.Visible = false;
            Player_TwoHanded_attack_btn.Visible = false;
            VariousTests_lbl.Visible = false;
            Rally_btn.Visible = false;

            PHenemy.Name = "PH_Huntsman";
            PHenemy.HealthPoints = 15;
            PHenemy.DamageDiceCount = 2;
            PHenemy.DamageDiceSides = 4;
            PHenemy.DefenseDice = 1;
            PHenemy.IsBoss = true;

            Enemy_Battle_Name_lbl.Text = PHenemy.Name;
            Enemy_Battle_HP_lbl.Text = ($"HP: {Convert.ToString(PHenemy.HealthPoints)}");

            Char_Battle_Name_lbl.Text = player.charName;
            Char_Battle_HP_lbl.Text = ($"HP: {Convert.ToString(player.HealthPoints)}");


            var AllCharacteristicsList = new List<string>();
            AllCharacteristicsList.AddRange(player.MinorCharacteristics.Concat((player.MajorCharacteristics.Concat(player.MediumCharacteristics))));

            ComboBox_CharacteristicTest.DataSource = AllCharacteristicsList;


            var AllAbilitiesList = new List<string>();
            AllAbilitiesList.AddRange(player.StrongAbilities.Concat((player.WeakAbilities)));

            ComboBox_AbilitiesTest.DataSource = AllAbilitiesList;

        }

        private void Start_fight_btn_Click(object sender, EventArgs e)
        {
            var playerRolls = Character.DiceThrow();

            var result = CountSpecificNumbers(playerRolls);

            if (player.EquippedWeapon is Ranged_Weapon)
            {
                MessageBox.Show($"{player.charName} starts the fight due to having a ranged weapon equipped");

            }
            else
            {
                int ones = result.Ones;
                int successes = result.Successes;

                MessageBox.Show($"Player rolled: {playerRolls.d1}, {playerRolls.d2}. Fives/Sixes count: {result.Successes}. Ones count: {result.Ones}");



                var enemyRolls = Enemy.DiceThrow();

                var resultEnemy = CountSpecificNumbers(enemyRolls);

                int onesEnemy = resultEnemy.Ones;
                int successesEnemy = resultEnemy.Successes;
                MessageBox.Show($"Enemy rolled: {enemyRolls.d1}, {enemyRolls.d2}. Fives/Sixes count: {resultEnemy.Successes}. Ones count: {resultEnemy.Ones}");




                if (result.Successes > resultEnemy.Successes || ((result.Successes, result.Ones) == (resultEnemy.Successes, resultEnemy.Ones)) && (PHenemy.IsBoss != true))
                {
                    MessageBox.Show($"{player.charName} starts the fight!");
                }

                else if (result.Ones < resultEnemy.Ones)
                {
                    MessageBox.Show($"{player.charName} starts the fight!");
                }

                else
                {
                    MessageBox.Show($"{PHenemy.Name} starts the fight!");
                }
            }
            Start_fight_btn.Dispose();
            Enemy_attack_btn.Visible = true;
            Player_attack_btn.Visible = true;
            Player_TwoHanded_attack_btn.Visible = true;
            VariousTests_lbl.Visible = true;
            PerilousAct_CheckBox.Visible = true;
            FightActive = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Player_attack_btn_Click(object sender, EventArgs e)
        {
            // 1. Calculate how many To-Hit dice to roll (Base - Penalties + Perilous Bonus)
            // Assuming base is 1 for now, adjust based on your character stats
            int baseDice = 2;
            int totalToHitDice = (baseDice - player.ToHitPenalty) + (IsPerilous ? 1 : 0);

            // Ensure we roll at least 1 die to avoid errors
            var toHitRolls = CombatSystem.RollDice(Math.Max(1, totalToHitDice), 6);
            string toHitDiceString = string.Join(", ", toHitRolls);

            bool hasSuccess = toHitRolls.Any(r => r >= 5);
            bool hasOne = toHitRolls.Any(r => r == 1);

            // 2. Handle the Perilous Penalty (If they roll a 1 while Perilous is active)
            if (IsPerilous && hasOne)
            {
                player.ToHitPenalty++;
                player.DamagePenalty++;
                MessageBox.Show($"PERILOUS FAIL! [{toHitDiceString}] \n A '1' was rolled. " +
                                "You lose 1 to-hit die and 1 damage die for the rest of the fight!");
                Penalty_lbl.Text = "Penalties active";
            }

            // 3. Resolve the Attack
            if (hasSuccess)
            {
                // Calculate Damage Dice: (Weapon Base + Perilous Bonus) - Penalty
                int bonusDie = IsPerilous ? 1 : 0;
                int finalDmgCount = player.EquippedWeapon.DamageDiceCount + bonusDie - player.DamagePenalty;

                // Roll for damage
                var damageResult = CombatSystem.CalculateDamage(
                    Math.Max(1, finalDmgCount),
                    player.EquippedWeapon.DamageDiceSides,
                    PHenemy.DefenseDice,
                    0);

                string damageDiceString = string.Join(", ", damageResult.rolls);

                PHenemy.HealthPoints = Math.Max(0, PHenemy.HealthPoints - damageResult.total);

                MessageBox.Show($"HIT! Accuracy: [{toHitDiceString}]\n" +
                                $"Dealt {damageResult.total} damage! Damage Dice: [{damageDiceString}]");

                if (PHenemy.HealthPoints <= 0)
                {
                    PHenemy.IsDead = true;
                    MessageBox.Show($"{PHenemy.Name} has been defeated!");
                }

                // Handle Partial Failure (Weapon Durability)
                if (hasOne)
                {
                    MessageBox.Show($"PARTIAL FAILURE! [{toHitDiceString}] Weapon loses 1 durability due to the '1'.");
                }
            }
            else
            {
                // Determine if it's a standard miss or a Critical Failure
                string failType = (hasOne && !hasSuccess) ? "CRITICAL FAILURE" : "MISS";
                MessageBox.Show($"{failType}! Accuracy Dice: [{toHitDiceString}]");
            }

            UpdateUI();
        }



        private void Enemy_attack_btn_Click(object sender, EventArgs e)
        {
            // 1. Capture the tuple (total damage and the list of dice)
            var result = CombatSystem.CalculateDamage(
                PHenemy.DamageDiceCount,
                PHenemy.DamageDiceSides,
                player.EquippedArmor.ArmorDice,
                CombatSystem.StatsDice(player));

            // 2. Extract values from the result
            int damage = result.total;
            string diceDetails = string.Join(", ", result.rolls);

            // 3. Apply damage to player
            player.HealthPoints = Math.Max(0, player.HealthPoints - damage);


            // 4. Show the message with the dice values
            MessageBox.Show($"Enemy dealt {damage} damage! Dice rolled: {diceDetails}");

            UpdateUI();
        }


        public void UpdateUI()
        {
            Char_Battle_HP_lbl.Text = $"HP: {player.HealthPoints}";
            Enemy_Battle_HP_lbl.Text = $"HP: {PHenemy.HealthPoints}";
            if (IsPerilous) label2.Text = "true";
            else label2.Text = "false";

            if (PHenemy.IsDead)
            {
                Rally_btn.Visible = true;
            }
        }

        private void Back_to_main_btn_Click(object sender, EventArgs e)
        {
            MainMenuForm Main1 = new MainMenuForm();
            Main1.Show();
            this.Close();
        }

        private void PerilousAct_CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (PerilousAct_CheckBox.Checked) IsPerilous = true;
            else IsPerilous = false;
        }

        private void ComboBox_CharacteristicTest_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedCharacteristic = ComboBox_CharacteristicTest.SelectedItem;
        }

        private void Characteristics_testRoll_btn_Click(object sender, EventArgs e)
        {
            var RollResult = new List<int>();

            if (player.MajorCharacteristics.Contains(ComboBox_CharacteristicTest.SelectedItem))
            {
                RollResult = CombatSystem.RollDice(3, 6);
                string toHitDiceString = string.Join(", ", RollResult);
                int sum = RollResult.Sum();
                MessageBox.Show($"You rolled: {toHitDiceString} ! \nSum: {sum}");
            }

            else if (player.MediumCharacteristics.Contains(ComboBox_CharacteristicTest.SelectedItem))
            {
                RollResult = CombatSystem.RollDice(2, 6);
                string toHitDiceString = string.Join(", ", RollResult);
                int sum = RollResult.Sum();
                MessageBox.Show($"You rolled: {toHitDiceString} ! \nSum: {sum}");
            }

            else if (player.MinorCharacteristics.Contains(ComboBox_CharacteristicTest.SelectedItem))
            {
                RollResult = CombatSystem.RollDice(1, 6);
                string toHitDiceString = string.Join(", ", RollResult);
                int sum = RollResult.Sum();
                MessageBox.Show($"You rolled: {toHitDiceString} !");
            }
        }

        private void Abilities_testRoll_btn_Click(object sender, EventArgs e)
        {
            var RollResult = new List<int>();

            if (player.StrongAbilities.Contains(ComboBox_AbilitiesTest.SelectedItem))
            {
                RollResult = CombatSystem.RollDice(3, 6);
                string toHitDiceString = string.Join(", ", RollResult);
                int sum = RollResult.Sum();
                MessageBox.Show($"You rolled: {toHitDiceString} ! \nSum: {sum}");
            }

            else if (player.WeakAbilities.Contains(ComboBox_AbilitiesTest.SelectedItem))
            {
                RollResult = CombatSystem.RollDice(2, 6);
                string toHitDiceString = string.Join(", ", RollResult);
                int sum = RollResult.Sum();
                MessageBox.Show($"You rolled: {toHitDiceString} ! \nSum: {sum}");
            }
        }

        private void LiftPenalties_btn_Click(object sender, EventArgs e)
        {
            if (player.ToHitPenalty > 0 && player.DamagePenalty > 0)
            {
                player.ToHitPenalty--;
                player.DamagePenalty--;
                Penalty_lbl.Text = "";
                MessageBox.Show("Penalties have been lifted!");
            }
            else
            {
                MessageBox.Show("No active penalties.");
            }
        }

        private void Rally_btn_Click(object sender, EventArgs e)
        {
            Random rally = new Random();

            int dice1 = rally.Next(1, 3);
            int dice2 = rally.Next(1, 3);
            int dice3 = rally.Next(1, 3);
            if (player.MajorCharacteristics.Contains("Constitution") && player.StrongAbilities.Contains("Rallying"))
            {
                int sumThree = dice1 + dice2 + dice3;
                MessageBox.Show($"You rolled: {dice1}, {dice2}, {dice3} ! \nHealed for: {sumThree}");
                player.HealthPoints += sumThree;
                UpdateUI();
            }

            else if ((player.MajorCharacteristics.Contains("Constitution") && player.WeakAbilities.Contains("Rallying")) ||
                (player.MinorCharacteristics.Contains("Constitution") && player.StrongAbilities.Contains("Rallying")) ||
                (player.MediumCharacteristics.Contains("Constitution") && player.StrongAbilities.Contains("Rallying")))
            {
                int sumTwo = dice1 + dice2;
                MessageBox.Show($"You rolled: {dice1}, {dice2} ! \nHealed for: {sumTwo}");
                player.HealthPoints += sumTwo;
                UpdateUI();
            }

            else
            {
                MessageBox.Show($"You rolled: {dice1} ! \nHealed for: {dice1}");
                player.HealthPoints += dice1;
                UpdateUI();
            }
        }

        private void OpenInventory_btn_Click(object sender, EventArgs e)
        {
            InventoryForm inventoryForm = new InventoryForm(player, this);
            inventoryForm.Show();
        }
    }
}
