using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class MainMenuForm : Form
    {

        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }

        private void Add_char_btn_Click(object sender, EventArgs e)
        {
            Form1 Character_create_form = new Form1();
            Character_create_form.EnteredThroughAddCharacterButton = true;
            Character_create_form.Show();

            this.Hide();
        }

        private void New_game_btn_Click(object sender, EventArgs e)
        {
            Form1 Character_create_form = new Form1();
            Character_create_form.EnteredThroughAddCharacterButton = false;
            if (CharRepository.allCharacters != null)
            {
                Character_create_form.Show();
            }
            this.Hide();

        }

        private void Continue_game_btn_Click(object sender, EventArgs e)
        {
            if (!CharRepository.allCharacters.Any())
            {
                MessageBox.Show("No characters created!");
                return;
            }

            // for now continuing with the hardcoded character
            BattleForm battleScreen = new BattleForm(CharRepository.allCharacters[0]);
            battleScreen.Show();
            this.Hide();
        }

        private void DeleteChar_btn_Click(object sender, EventArgs e)
        {
            DeleteCharForm deleteCharForm = new DeleteCharForm();
            deleteCharForm.Show();
        }

        private void ViewChar_btn_Click(object sender, EventArgs e)
        {
            ViewCharForm viewCharForm = new ViewCharForm();
            viewCharForm.Show();
        }
    }
}