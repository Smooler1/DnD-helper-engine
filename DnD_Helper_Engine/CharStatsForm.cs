using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DnD_Helper_Engine
{
    public partial class CharStatsForm : Form
    {
        private Character SelectedCharacter;
        public CharStatsForm(Character character)
        {
            InitializeComponent();
            SelectedCharacter = character;
            UpdateStats();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void UpdateStats()
        {
            statsName_lbl.Text = $"{SelectedCharacter.charName}";
            statsHP.Text += $"{SelectedCharacter.HealthPoints}";

            string characteristics =
                $"Major: \n {string.Join(",\n ", SelectedCharacter.MajorCharacteristics)}\n\n" +
                $"Medium: \n {string.Join(",\n ", SelectedCharacter.MediumCharacteristics)}\n\n" +
                $"Minor: \n {string.Join(",\n ", SelectedCharacter.MinorCharacteristics)}";

            statsCharacteristics_lbl.Text = characteristics;

            string abilities =
                $"Strong: \n {string.Join(",\n ", SelectedCharacter.StrongAbilities)}\n\n" +
                $"Weak: \n {string.Join(",\n ", SelectedCharacter.WeakAbilities)}";

            statsAbilities.Text = abilities;

            statsWeapon.Text = $"Weapon: \n{SelectedCharacter.EquippedWeapon?.Name ?? "None"}";
            statsArmor.Text = $"Armor: \n{SelectedCharacter.EquippedArmor?.Name ?? "None"}";
        }

        private void Edit_btn_Click(object sender, EventArgs e)
        {
            EditCharForm editForm = new EditCharForm(SelectedCharacter);
            editForm.Show();
            this.Close();
        }
    }
}
