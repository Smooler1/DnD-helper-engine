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
    public partial class DeleteCharForm : Form
    {
        public DeleteCharForm()
        {
            InitializeComponent();
        }

        private void DeleteCharForm_Load(object sender, EventArgs e)
        {
            RefreshCharacterButtons();
        }

        private void RefreshCharacterButtons()
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (var character in CharRepository.allCharacters)
            {
                Button charButton = new Button();
                charButton.Text = character.charName;
                charButton.Width = 200;
                charButton.Height = 50;
                charButton.Click += (s, args) =>
                {
                    if (MessageBox.Show($"Are you sure you want to delete {character.charName}?", 
                        "Confirm Delete", 
                        MessageBoxButtons.YesNo, 
                        MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        CharRepository.allCharacters.Remove(character);
                        CharRepository.SaveCharacters();
                        RefreshCharacterButtons();
                    }
                };

                flowLayoutPanel1.Controls.Add(charButton);
            }
        }
    }
}
