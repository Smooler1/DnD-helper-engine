namespace DnD_Helper_Engine
{
    partial class EditCharForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Exit_btn = new Button();
            Stats_Name_lbl = new Label();
            All_Stats_lbl = new Label();
            FinishEditing_btn = new Button();
            generalTip = new ToolTip(components);
            Stats_Characteristics_and_stuff_lbl = new Label();
            ComboBox_Armor = new ComboBox();
            ability_category_label6 = new Label();
            ability_category_label5 = new Label();
            ability_category_label4 = new Label();
            ability_category_label3 = new Label();
            ability_category_label2 = new Label();
            ability_category_label = new Label();
            equipment_label = new Label();
            ComboBox_Weapons = new ComboBox();
            abilities_label = new Label();
            characteristics_announce_label = new Label();
            checkedListBox_Abilities = new CheckedListBox();
            label_characteristic_scale = new Label();
            checkedListBox_Characteristics_Minor = new CheckedListBox();
            checkedListBox_Characteristics_Medium = new CheckedListBox();
            checkedListBox_Characteristics_Major = new CheckedListBox();
            Text_box_name_enter = new TextBox();
            EditCharacterName_lbl = new Label();
            StatList_lbl = new Label();
            SuspendLayout();
            // 
            // Exit_btn
            // 
            Exit_btn.Location = new Point(28, 775);
            Exit_btn.Name = "Exit_btn";
            Exit_btn.Size = new Size(55, 35);
            Exit_btn.TabIndex = 47;
            Exit_btn.Text = "Exit";
            Exit_btn.UseVisualStyleBackColor = true;
            Exit_btn.Click += Exit_btn_Click;
            // 
            // Stats_Name_lbl
            // 
            Stats_Name_lbl.AutoSize = true;
            Stats_Name_lbl.BackColor = Color.WhiteSmoke;
            Stats_Name_lbl.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Stats_Name_lbl.Location = new Point(1476, 162);
            Stats_Name_lbl.Margin = new Padding(4, 0, 4, 0);
            Stats_Name_lbl.Name = "Stats_Name_lbl";
            Stats_Name_lbl.Size = new Size(51, 20);
            Stats_Name_lbl.TabIndex = 45;
            Stats_Name_lbl.Text = "Name";
            // 
            // All_Stats_lbl
            // 
            All_Stats_lbl.AutoSize = true;
            All_Stats_lbl.BackColor = Color.LightGray;
            All_Stats_lbl.Font = new Font("Microsoft Sans Serif", 13.74545F, FontStyle.Regular, GraphicsUnit.Point, 204);
            All_Stats_lbl.Location = new Point(1421, 109);
            All_Stats_lbl.Margin = new Padding(4, 0, 4, 0);
            All_Stats_lbl.MaximumSize = new Size(1332, 1460);
            All_Stats_lbl.MinimumSize = new Size(300, 600);
            All_Stats_lbl.Name = "All_Stats_lbl";
            All_Stats_lbl.Size = new Size(300, 600);
            All_Stats_lbl.TabIndex = 44;
            All_Stats_lbl.Text = "                Your stats";
            // 
            // FinishEditing_btn
            // 
            FinishEditing_btn.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FinishEditing_btn.Location = new Point(1476, 713);
            FinishEditing_btn.Margin = new Padding(4);
            FinishEditing_btn.MaximumSize = new Size(1333, 1462);
            FinishEditing_btn.MinimumSize = new Size(67, 73);
            FinishEditing_btn.Name = "FinishEditing_btn";
            FinishEditing_btn.Size = new Size(197, 73);
            FinishEditing_btn.TabIndex = 43;
            FinishEditing_btn.Text = "Confirm";
            FinishEditing_btn.UseVisualStyleBackColor = true;
            FinishEditing_btn.Click += FinishEditing_btn_Click;
            // 
            // Stats_Characteristics_and_stuff_lbl
            // 
            Stats_Characteristics_and_stuff_lbl.AutoSize = true;
            Stats_Characteristics_and_stuff_lbl.BackColor = Color.WhiteSmoke;
            Stats_Characteristics_and_stuff_lbl.Font = new Font("Microsoft Sans Serif", 8.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Stats_Characteristics_and_stuff_lbl.Location = new Point(1440, 216);
            Stats_Characteristics_and_stuff_lbl.Margin = new Padding(4, 0, 4, 0);
            Stats_Characteristics_and_stuff_lbl.Name = "Stats_Characteristics_and_stuff_lbl";
            Stats_Characteristics_and_stuff_lbl.Size = new Size(95, 112);
            Stats_Characteristics_and_stuff_lbl.TabIndex = 46;
            Stats_Characteristics_and_stuff_lbl.Text = "Characteristics\r\n\r\nMajor:\r\n\r\nMedium:\r\n\r\nMinor:";
            // 
            // ComboBox_Armor
            // 
            ComboBox_Armor.DropDownStyle = ComboBoxStyle.DropDownList;
            ComboBox_Armor.FormattingEnabled = true;
            ComboBox_Armor.Location = new Point(1190, 332);
            ComboBox_Armor.Margin = new Padding(3, 4, 3, 4);
            ComboBox_Armor.Name = "ComboBox_Armor";
            ComboBox_Armor.Size = new Size(161, 27);
            ComboBox_Armor.TabIndex = 42;
            ComboBox_Armor.SelectedIndexChanged += ComboBox_Armor_SelectedIndexChanged;
            ComboBox_Armor.MouseHover += ComboBox_Armor_MouseHover;
            // 
            // ability_category_label6
            // 
            ability_category_label6.AutoSize = true;
            ability_category_label6.FlatStyle = FlatStyle.System;
            ability_category_label6.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ability_category_label6.Location = new Point(719, 548);
            ability_category_label6.Name = "ability_category_label6";
            ability_category_label6.Size = new Size(31, 16);
            ability_category_label6.TabIndex = 41;
            ability_category_label6.Text = "San";
            // 
            // ability_category_label5
            // 
            ability_category_label5.AutoSize = true;
            ability_category_label5.FlatStyle = FlatStyle.System;
            ability_category_label5.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ability_category_label5.Location = new Point(708, 507);
            ability_category_label5.Name = "ability_category_label5";
            ability_category_label5.Size = new Size(42, 16);
            ability_category_label5.TabIndex = 40;
            ability_category_label5.Text = "Knowl";
            // 
            // ability_category_label4
            // 
            ability_category_label4.AutoSize = true;
            ability_category_label4.FlatStyle = FlatStyle.System;
            ability_category_label4.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ability_category_label4.Location = new Point(715, 463);
            ability_category_label4.Name = "ability_category_label4";
            ability_category_label4.Size = new Size(35, 16);
            ability_category_label4.TabIndex = 39;
            ability_category_label4.Text = "Perc";
            // 
            // ability_category_label3
            // 
            ability_category_label3.AutoSize = true;
            ability_category_label3.FlatStyle = FlatStyle.System;
            ability_category_label3.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ability_category_label3.Location = new Point(709, 423);
            ability_category_label3.Name = "ability_category_label3";
            ability_category_label3.Size = new Size(41, 16);
            ability_category_label3.TabIndex = 38;
            ability_category_label3.Text = "Const";
            // 
            // ability_category_label2
            // 
            ability_category_label2.AutoSize = true;
            ability_category_label2.FlatStyle = FlatStyle.System;
            ability_category_label2.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ability_category_label2.Location = new Point(719, 382);
            ability_category_label2.Name = "ability_category_label2";
            ability_category_label2.Size = new Size(31, 16);
            ability_category_label2.TabIndex = 37;
            ability_category_label2.Text = "Dex";
            // 
            // ability_category_label
            // 
            ability_category_label.AutoSize = true;
            ability_category_label.FlatStyle = FlatStyle.System;
            ability_category_label.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ability_category_label.Location = new Point(727, 337);
            ability_category_label.Name = "ability_category_label";
            ability_category_label.Size = new Size(23, 16);
            ability_category_label.TabIndex = 36;
            ability_category_label.Text = "Str";
            // 
            // equipment_label
            // 
            equipment_label.AutoSize = true;
            equipment_label.Font = new Font("Microsoft Sans Serif", 15.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            equipment_label.Location = new Point(1118, 261);
            equipment_label.Name = "equipment_label";
            equipment_label.Size = new Size(129, 29);
            equipment_label.TabIndex = 35;
            equipment_label.Text = "Equipment";
            // 
            // ComboBox_Weapons
            // 
            ComboBox_Weapons.DropDownStyle = ComboBoxStyle.DropDownList;
            ComboBox_Weapons.FormattingEnabled = true;
            ComboBox_Weapons.Location = new Point(1010, 332);
            ComboBox_Weapons.Margin = new Padding(3, 4, 3, 4);
            ComboBox_Weapons.Name = "ComboBox_Weapons";
            ComboBox_Weapons.Size = new Size(161, 27);
            ComboBox_Weapons.TabIndex = 34;
            ComboBox_Weapons.SelectedIndexChanged += ComboBox_Weapons_SelectedIndexChanged;
            ComboBox_Weapons.MouseHover += ComboBox_Weapons_MouseHover;
            // 
            // abilities_label
            // 
            abilities_label.AutoSize = true;
            abilities_label.Font = new Font("Microsoft Sans Serif", 15.05455F, FontStyle.Regular, GraphicsUnit.Point, 0);
            abilities_label.Location = new Point(779, 255);
            abilities_label.Name = "abilities_label";
            abilities_label.Size = new Size(98, 29);
            abilities_label.TabIndex = 33;
            abilities_label.Text = "Abilities";
            // 
            // characteristics_announce_label
            // 
            characteristics_announce_label.AutoSize = true;
            characteristics_announce_label.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 204);
            characteristics_announce_label.Location = new Point(223, 255);
            characteristics_announce_label.Name = "characteristics_announce_label";
            characteristics_announce_label.Size = new Size(171, 29);
            characteristics_announce_label.TabIndex = 32;
            characteristics_announce_label.Text = "Characteristics";
            // 
            // checkedListBox_Abilities
            // 
            checkedListBox_Abilities.BackColor = Color.White;
            checkedListBox_Abilities.CheckOnClick = true;
            checkedListBox_Abilities.FormattingEnabled = true;
            checkedListBox_Abilities.Items.AddRange(new object[] { "Heavy weapons", "Heavy firearms", "Light weapons", "Light firearms", "Armor", "Rallying ", "Environnement", "Human", "Esoteric", "Mechanical ", "Willpower", "Lucidity" });
            checkedListBox_Abilities.Location = new Point(756, 326);
            checkedListBox_Abilities.Margin = new Padding(3, 4, 3, 4);
            checkedListBox_Abilities.Name = "checkedListBox_Abilities";
            checkedListBox_Abilities.RightToLeft = RightToLeft.No;
            checkedListBox_Abilities.Size = new Size(159, 256);
            checkedListBox_Abilities.TabIndex = 31;
            checkedListBox_Abilities.ItemCheck += checkedListBox_Abilities_ItemCheck_1;
            // 
            // label_characteristic_scale
            // 
            label_characteristic_scale.AutoSize = true;
            label_characteristic_scale.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label_characteristic_scale.Location = new Point(117, 326);
            label_characteristic_scale.Name = "label_characteristic_scale";
            label_characteristic_scale.Size = new Size(424, 24);
            label_characteristic_scale.TabIndex = 30;
            label_characteristic_scale.Text = "Major                        Medium                          Minor\r\n";
            // 
            // checkedListBox_Characteristics_Minor
            // 
            checkedListBox_Characteristics_Minor.CheckOnClick = true;
            checkedListBox_Characteristics_Minor.FormattingEnabled = true;
            checkedListBox_Characteristics_Minor.Items.AddRange(new object[] { "Strength", "Dexterity", "Constitution", "Perception", "Knowledge", "Sanity", "Persuasion", "Stubbornness" });
            checkedListBox_Characteristics_Minor.Location = new Point(448, 367);
            checkedListBox_Characteristics_Minor.Margin = new Padding(3, 4, 3, 4);
            checkedListBox_Characteristics_Minor.Name = "checkedListBox_Characteristics_Minor";
            checkedListBox_Characteristics_Minor.Size = new Size(145, 172);
            checkedListBox_Characteristics_Minor.TabIndex = 29;
            checkedListBox_Characteristics_Minor.ItemCheck += checkedListBox_Characteristics_Minor_ItemCheck;
            // 
            // checkedListBox_Characteristics_Medium
            // 
            checkedListBox_Characteristics_Medium.CheckOnClick = true;
            checkedListBox_Characteristics_Medium.FormattingEnabled = true;
            checkedListBox_Characteristics_Medium.Items.AddRange(new object[] { "Strength", "Dexterity", "Constitution", "Perception", "Knowledge", "Sanity", "Persuasion", "Stubbornness" });
            checkedListBox_Characteristics_Medium.Location = new Point(261, 367);
            checkedListBox_Characteristics_Medium.Margin = new Padding(3, 4, 3, 4);
            checkedListBox_Characteristics_Medium.Name = "checkedListBox_Characteristics_Medium";
            checkedListBox_Characteristics_Medium.Size = new Size(141, 172);
            checkedListBox_Characteristics_Medium.TabIndex = 28;
            checkedListBox_Characteristics_Medium.ItemCheck += checkedListBox_Characteristics_Medium_ItemCheck;
            // 
            // checkedListBox_Characteristics_Major
            // 
            checkedListBox_Characteristics_Major.CheckOnClick = true;
            checkedListBox_Characteristics_Major.FormattingEnabled = true;
            checkedListBox_Characteristics_Major.Items.AddRange(new object[] { "Strength", "Dexterity", "Constitution", "Perception", "Knowledge", "Sanity", "Persuasion", "Stubbornness" });
            checkedListBox_Characteristics_Major.Location = new Point(80, 367);
            checkedListBox_Characteristics_Major.Margin = new Padding(3, 4, 3, 4);
            checkedListBox_Characteristics_Major.Name = "checkedListBox_Characteristics_Major";
            checkedListBox_Characteristics_Major.Size = new Size(143, 172);
            checkedListBox_Characteristics_Major.TabIndex = 27;
            checkedListBox_Characteristics_Major.ItemCheck += checkedListBox_Characteristics_Major_ItemCheck;
            // 
            // Text_box_name_enter
            // 
            Text_box_name_enter.Font = new Font("Microsoft Sans Serif", 12.4F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Text_box_name_enter.Location = new Point(117, 84);
            Text_box_name_enter.Margin = new Padding(3, 4, 3, 4);
            Text_box_name_enter.Name = "Text_box_name_enter";
            Text_box_name_enter.Size = new Size(325, 29);
            Text_box_name_enter.TabIndex = 26;
            Text_box_name_enter.KeyDown += Text_box_name_enter_KeyDown;
            // 
            // EditCharacterName_lbl
            // 
            EditCharacterName_lbl.AutoSize = true;
            EditCharacterName_lbl.Font = new Font("Microsoft Sans Serif", 20.1F, FontStyle.Regular, GraphicsUnit.Point, 204);
            EditCharacterName_lbl.Location = new Point(710, 12);
            EditCharacterName_lbl.MaximumSize = new Size(1333, 1462);
            EditCharacterName_lbl.MinimumSize = new Size(13, 15);
            EditCharacterName_lbl.Name = "EditCharacterName_lbl";
            EditCharacterName_lbl.Size = new Size(206, 35);
            EditCharacterName_lbl.TabIndex = 25;
            EditCharacterName_lbl.Text = "Edit character";
            // 
            // StatList_lbl
            // 
            StatList_lbl.AutoSize = true;
            StatList_lbl.BackColor = Color.WhiteSmoke;
            StatList_lbl.Font = new Font("Microsoft Sans Serif", 8.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            StatList_lbl.Location = new Point(1440, 216);
            StatList_lbl.Margin = new Padding(4, 0, 4, 0);
            StatList_lbl.Name = "StatList_lbl";
            StatList_lbl.Size = new Size(95, 112);
            StatList_lbl.TabIndex = 48;
            StatList_lbl.Text = "Characteristics\r\n\r\nMajor:\r\n\r\nMedium:\r\n\r\nMinor:";
            // 
            // EditCharForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1748, 821);
            Controls.Add(StatList_lbl);
            Controls.Add(Exit_btn);
            Controls.Add(Stats_Name_lbl);
            Controls.Add(All_Stats_lbl);
            Controls.Add(FinishEditing_btn);
            Controls.Add(Stats_Characteristics_and_stuff_lbl);
            Controls.Add(ComboBox_Armor);
            Controls.Add(ability_category_label6);
            Controls.Add(ability_category_label5);
            Controls.Add(ability_category_label4);
            Controls.Add(ability_category_label3);
            Controls.Add(ability_category_label2);
            Controls.Add(ability_category_label);
            Controls.Add(equipment_label);
            Controls.Add(ComboBox_Weapons);
            Controls.Add(abilities_label);
            Controls.Add(characteristics_announce_label);
            Controls.Add(checkedListBox_Abilities);
            Controls.Add(label_characteristic_scale);
            Controls.Add(checkedListBox_Characteristics_Minor);
            Controls.Add(checkedListBox_Characteristics_Medium);
            Controls.Add(checkedListBox_Characteristics_Major);
            Controls.Add(Text_box_name_enter);
            Controls.Add(EditCharacterName_lbl);
            Name = "EditCharForm";
            Text = "EditCharForm";
            Load += EditCharForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Exit_btn;
        private Label Stats_Name_lbl;
        private Label All_Stats_lbl;
        private Button FinishEditing_btn;
        private ToolTip generalTip;
        private Label Stats_Characteristics_and_stuff_lbl;
        private ComboBox ComboBox_Armor;
        private Label ability_category_label6;
        private Label ability_category_label5;
        private Label ability_category_label4;
        private Label ability_category_label3;
        private Label ability_category_label2;
        private Label ability_category_label;
        private Label equipment_label;
        private ComboBox ComboBox_Weapons;
        private Label abilities_label;
        private Label characteristics_announce_label;
        private CheckedListBox checkedListBox_Abilities;
        private Label label_characteristic_scale;
        private CheckedListBox checkedListBox_Characteristics_Minor;
        private CheckedListBox checkedListBox_Characteristics_Medium;
        private CheckedListBox checkedListBox_Characteristics_Major;
        private TextBox Text_box_name_enter;
        private Label EditCharacterName_lbl;
        private Label StatList_lbl;
    }
}