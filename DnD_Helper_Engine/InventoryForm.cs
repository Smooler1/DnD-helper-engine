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
    public partial class InventoryForm : Form
    {
        private Character player;
        private readonly BattleForm battleForm;

        public InventoryForm(Character selectedChar, BattleForm battleForm)
        {
            InitializeComponent();
            player = selectedChar;
            this.battleForm = battleForm;
        }

        private void Inventory_Load(object sender, EventArgs e)
        {
            RefreshCharacterButtons();
        }

        private void RefreshCharacterButtons()
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (var item in player.charInventory)
            {
                Button itemButton = new Button
                {
                    Text = item.Name,
                    Width = 355,
                    Height = 50
                };

                itemButton.Click += (s, args) =>
                {
                    if (item.Name == "Blood vial")
                    {
                        MessageBox.Show("Used Blood vial, 8 hp restored");
                        player.HealthPoints += 8;
                        player.charInventory.Remove(item);
                    }
                    RefreshCharacterButtons();
                    battleForm.UpdateUI();
                };

                flowLayoutPanel1.Controls.Add(itemButton);
            }

        }

    }
}
