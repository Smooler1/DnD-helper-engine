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
    public partial class ViewCharForm : Form
    {
        public ViewCharForm()
        {
            InitializeComponent();
        }

        private void ViewCharForm_Load(object sender, EventArgs e)
        {
            RefreshCharacterButtons();
        }
        private void RefreshCharacterButtons()
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (var character in CharRepository.allCharacters)
            {
                Button charButton = new Button
                {
                    Text = character.charName,
                    Width = 200,
                    Height = 50
                };


                charButton.Click += (s, args) =>
                {
                    CharStatsForm charStatsForm = new CharStatsForm(character);
                    charStatsForm.Show();
                };

                flowLayoutPanel1.Controls.Add(charButton);
            }

        }
    }
}

