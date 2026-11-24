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
    public partial class EditCharForm : Form
    {
        private Character CharacrerEdit;
        private bool isLoading;

        private List<string> chosenMajorCharacteristics = new();
        private List<string> chosenMediumCharacteristics = new();
        private List<string> chosenMinorCharacteristics = new();
        private List<string> chosenStrongAbilities = new();
        private List<string> chosenWeakAbilities = new();
        public EditCharForm(Character viewedCharacter)
        {
            CharacrerEdit = viewedCharacter;
            InitializeComponent();
        }

        private void RefreshStatsBox()
        {
            string weaponText = "None";
            if (CharacrerEdit.EquippedWeapon != null)
            { weaponText = CharacrerEdit.EquippedWeapon.Name; }

            string armorText = "None";
            if (CharacrerEdit.EquippedArmor != null)
            { armorText = CharacrerEdit.EquippedArmor.Name; }


            string strongText = "";
            for (int i = 0; i < chosenStrongAbilities.Count; i++)
            {
                if (i > 0 && i % 2 == 0)
                    strongText += ", \n";
                strongText += chosenStrongAbilities[i];

                if (i % 2 == 0 && i + 1 < chosenStrongAbilities.Count)
                    strongText += ", ";
            }


            string weakText = "";
            if (chosenStrongAbilities.Count == 6)
            {
                for (int i = 0; i < chosenWeakAbilities.Count; i++)
                {
                    if (i > 0 && i % 2 == 0)
                        weakText += ", \n";
                    weakText += chosenWeakAbilities[i];

                    if (i % 2 == 0 && i + 1 < chosenWeakAbilities.Count)
                        weakText += ", ";
                }
            }


            string mediumText = "";
            for (int i = 0; i < chosenMediumCharacteristics.Count; i++)
            {
                if (i > 0 && i % 2 == 0)    
                    mediumText += ",\n";

                mediumText += chosenMediumCharacteristics[i];

                if (i % 2 == 0 && i + 1 < chosenMediumCharacteristics.Count)
                    mediumText += ", ";
            }

            StatList_lbl.Text = "Characteristics\n\n" +
                $"Major: {string.Join(", ", chosenMajorCharacteristics)}\n\n" +
                $"Medium: {mediumText}\n\n" +
                $"Minor: {string.Join(", ", chosenMinorCharacteristics)}\n\n\n" +
                "Abilities\n\n" +
                $"Strong: {strongText}\n\n" +
                $"Weak: {weakText}\n\n\n" +
                "Equipment\n\n" +
                $"Weapon: {weaponText}\n" +
                $"Armor: {armorText}";

            if (chosenMajorCharacteristics.Contains("Constitution"))
            { CharacrerEdit.HealthPoints = 18; }

            if (chosenMediumCharacteristics.Contains("Constitution"))
            { CharacrerEdit.HealthPoints = 12; }

            if (chosenMinorCharacteristics.Contains("Constitution"))
            { CharacrerEdit.HealthPoints = 6; }
        }

        private void EditCharForm_Load(object sender, EventArgs e)
        {
            isLoading = true;

            chosenMajorCharacteristics =
                CharacrerEdit.MajorCharacteristics.ToList();

            chosenMediumCharacteristics =
                CharacrerEdit.MediumCharacteristics.ToList();

            chosenMinorCharacteristics =
                CharacrerEdit.MinorCharacteristics.ToList();

            chosenStrongAbilities =
                CharacrerEdit.StrongAbilities.ToList();

            SetCheckedItems(
                checkedListBox_Characteristics_Major,
                chosenMajorCharacteristics);

            SetCheckedItems(
                checkedListBox_Characteristics_Medium,
                chosenMediumCharacteristics);

            SetCheckedItems(
                checkedListBox_Characteristics_Minor,
                chosenMinorCharacteristics);

            SetCheckedItems(
                checkedListBox_Abilities,
                chosenStrongAbilities);

            Stats_Name_lbl.Text = CharacrerEdit.charName;
            Text_box_name_enter.Text = CharacrerEdit.charName;

            var armorList = new List<Armor>
            {
                new Armor { Name = "Select armor..." }
             };
            armorList.AddRange(ArmorRepository.allArmor);

            ComboBox_Armor.DataSource = armorList;
            ComboBox_Armor.DisplayMember = "Name";
            ComboBox_Armor.SelectedIndex = 0;

            int armorIndex = ComboBox_Armor.Items
            .Cast<Armor>()
            .ToList()
            .FindIndex(armor => armor.Name == CharacrerEdit.EquippedArmor?.Name);

            if (armorIndex >= 0)
            {
                ComboBox_Armor.SelectedIndex = armorIndex;
            }


            var weaponList = new List<Weapon>
            {
                new Melee_Weapon { Name = "Select a weapon..." }
             };
            weaponList.AddRange(WeaponRepository.AllWeapons);

            ComboBox_Weapons.DataSource = weaponList;
            ComboBox_Weapons.DisplayMember = "Name";
            ComboBox_Weapons.SelectedIndex = 0;

            int weaponIndex = ComboBox_Weapons.Items
            .Cast<Weapon>()
            .ToList()
            .FindIndex(weapon => weapon.Name == CharacrerEdit.EquippedWeapon?.Name);

            if (weaponIndex >= 0)
            {
                ComboBox_Weapons.SelectedIndex = weaponIndex;
            }

            UpdateTemporaryAbilityLists();
            RefreshStatsBox();
            isLoading = false;
        }

        private void UpdateTemporaryAbilityLists()
        {
            chosenWeakAbilities = checkedListBox_Abilities.Items
                .Cast<string>()
                .Where(ability => !chosenStrongAbilities.Contains(ability))
                .ToList();
        }

        private void checkedListBox_Characteristics_Major_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            Characteristics_ItemCheck(sender, e);
        }

        private void checkedListBox_Characteristics_Medium_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            Characteristics_ItemCheck(sender, e);
        }

        private void checkedListBox_Characteristics_Minor_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            Characteristics_ItemCheck(sender, e);
        }

        private void Characteristics_ItemCheck(
            object sender,
            ItemCheckEventArgs e)
        {
            if (isLoading)
            {
                return;
            }

            CheckedListBox listBox = (CheckedListBox)sender;
            string item = listBox.Items[e.Index].ToString();

            List<string> selectedList;
            int maximum;

            if (listBox == checkedListBox_Characteristics_Major)
            {
                selectedList = chosenMajorCharacteristics;
                maximum = 2;
            }
            else if (listBox == checkedListBox_Characteristics_Medium)
            {
                selectedList = chosenMediumCharacteristics;
                maximum = 4;
            }
            else
            {
                selectedList = chosenMinorCharacteristics;
                maximum = 2;
            }

            if (e.NewValue == CheckState.Checked)
            {
                bool alreadySelectedElsewhere =
                    (listBox != checkedListBox_Characteristics_Major &&
                     chosenMajorCharacteristics.Contains(item))
                    ||
                    (listBox != checkedListBox_Characteristics_Medium &&
                     chosenMediumCharacteristics.Contains(item))
                    ||
                    (listBox != checkedListBox_Characteristics_Minor &&
                     chosenMinorCharacteristics.Contains(item));

                if (alreadySelectedElsewhere)
                {
                    MessageBox.Show(
                        $"{item} is already selected in another characteristic category.");

                    e.NewValue = CheckState.Unchecked;
                    return;
                }

                if (selectedList.Count >= maximum &&
                    !selectedList.Contains(item))
                {
                    MessageBox.Show($"You can only select {maximum} items here.");
                    e.NewValue = CheckState.Unchecked;
                    return;
                }

                if (!selectedList.Contains(item))
                {
                    selectedList.Add(item);
                }
            }
            else
            {
                selectedList.Remove(item);
            }
            RefreshStatsBox();
        }

        private void AbilitiesItemCheck(
            object sender,
            ItemCheckEventArgs e)
        {
            if (isLoading)
            {
                return;
            }

            string ability = checkedListBox_Abilities.Items[e.Index].ToString();

            if (e.NewValue == CheckState.Checked)
            {
                if (chosenStrongAbilities.Count >= 6 &&
                    !chosenStrongAbilities.Contains(ability))
                {
                    MessageBox.Show("You can only select 6 strong abilities.");
                    e.NewValue = CheckState.Unchecked;
                    return;
                }

                if (!chosenStrongAbilities.Contains(ability))
                {
                    chosenStrongAbilities.Add(ability);
                }
            }
            else
            {
                chosenStrongAbilities.Remove(ability);
            }

            UpdateTemporaryAbilityLists();
            RefreshStatsBox();
        }

        private static void SetCheckedItems(CheckedListBox listBox, List<string> selectedItems)
        {
            for (int i = 0; i < listBox.Items.Count; i++)
            {
                string item = listBox.Items[i].ToString();
                listBox.SetItemChecked(i, selectedItems.Contains(item));
            }
        }

        private void checkedListBox_Abilities_ItemCheck_1(object sender, ItemCheckEventArgs e)
        {
            AbilitiesItemCheck(sender, e);
        }

        private void Text_box_name_enter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string charName = Text_box_name_enter.Text.Trim();

                if (!string.IsNullOrEmpty(charName) && charName.Length < 15)
                {
                    Stats_Name_lbl.Text = charName;
                    CharacrerEdit.charName = charName;
                }

                else if (charName.Length >= 15)
                {
                    MessageBox.Show("This name is too long.");
                }

                e.SuppressKeyPress = true;
            }
        }

        private void ComboBox_Weapons_SelectedIndexChanged(object sender, EventArgs e)
        {
            Weapon SelectedWeapon = ComboBox_Weapons.SelectedItem as Weapon;
            if (SelectedWeapon != null && SelectedWeapon.Name != "Select a weapon...")
            {
                CharacrerEdit.EquippedWeapon = SelectedWeapon;
            }

            RefreshStatsBox();
        }

        private void ComboBox_Weapons_MouseHover(object sender, EventArgs e)
        {
            if (ComboBox_Weapons.SelectedItem is Weapon w && w.Name != "Select a weapon...")
            {
                generalTip.SetToolTip(ComboBox_Weapons, $"Damage: {w.Damage} \nEffect: {w.SpecialEffect}");
            }
            else if (ComboBox_Weapons.SelectedItem is Weapon w2 && w2.Name == "Select a weapon...")
            {
                generalTip.SetToolTip(ComboBox_Weapons, "Select a weapon from the list below.");
            }
        }

        private void ComboBox_Armor_SelectedIndexChanged(object sender, EventArgs e)
        {
            Armor SelectedArmor = ComboBox_Armor.SelectedItem as Armor;
            if (SelectedArmor != null && SelectedArmor.Name != "Select armor...")
            {
                CharacrerEdit.EquippedArmor = SelectedArmor;
            }

            RefreshStatsBox();
        }

        private void ComboBox_Armor_MouseHover(object sender, EventArgs e)
        {
            if (ComboBox_Armor.SelectedItem is Armor a && a.Name != "Select armor...")
            {
                generalTip.SetToolTip(ComboBox_Armor, $"Type: {a.Type} \nEffect: {a.SpecialEffect}");
            }
            else if (ComboBox_Armor.SelectedItem is Armor b && b.Name == "Select armor...")
            {
                generalTip.SetToolTip(ComboBox_Armor, "Select armor from the list below.");
            }
        }

        private void FinishEditing_btn_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to confirm this edit?",
                "Confirm Editing",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            CharacrerEdit.MajorCharacteristics = chosenMajorCharacteristics;
            CharacrerEdit.MediumCharacteristics = chosenMediumCharacteristics;
            CharacrerEdit.MinorCharacteristics = chosenMinorCharacteristics;

            CharacrerEdit.StrongAbilities = chosenStrongAbilities;
            CharacrerEdit.WeakAbilities = chosenWeakAbilities;
            CharRepository.SaveCharacters();

            CharStatsForm charStatsForm = new CharStatsForm(CharacrerEdit);
            charStatsForm.Show();
            this.Close();

        }

        private void Exit_btn_Click(object sender, EventArgs e)
        {
            CharStatsForm charStatsForm = new CharStatsForm(CharacrerEdit);
            charStatsForm.Show();
            this.Close();
        }
    }
}
