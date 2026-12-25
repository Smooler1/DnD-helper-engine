namespace DnD_Helper_Engine
{
    partial class BattleForm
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
            Char_Battle_Name_lbl = new Label();
            Enemy_Battle_Name_lbl = new Label();
            Char_Battle_HP_lbl = new Label();
            Enemy_Battle_HP_lbl = new Label();
            Start_fight_btn = new Button();
            LocationName_lbl = new Label();
            Back_to_main_btn = new Button();
            Player_attack_btn = new Button();
            Enemy_attack_btn = new Button();
            Player_TwoHanded_attack_btn = new Button();
            VariousTests_lbl = new Label();
            PerilousAct_CheckBox = new CheckBox();
            label2 = new Label();
            ComboBox_CharacteristicTest = new ComboBox();
            ComboBox_AbilitiesTest = new ComboBox();
            Characteristics_testRoll_btn = new Button();
            Abilities_testRoll_btn = new Button();
            LiftPenalties_btn = new Button();
            Penalty_lbl = new Label();
            Rally_btn = new Button();
            OpenInventory_btn = new Button();
            SuspendLayout();
            // 
            // Char_Battle_Name_lbl
            // 
            Char_Battle_Name_lbl.AutoSize = true;
            Char_Battle_Name_lbl.Font = new Font("Segoe UI", 15.1636362F);
            Char_Battle_Name_lbl.Location = new Point(30, 26);
            Char_Battle_Name_lbl.Name = "Char_Battle_Name_lbl";
            Char_Battle_Name_lbl.Size = new Size(188, 32);
            Char_Battle_Name_lbl.TabIndex = 0;
            Char_Battle_Name_lbl.Text = "CharBattleName";
            // 
            // Enemy_Battle_Name_lbl
            // 
            Enemy_Battle_Name_lbl.AutoSize = true;
            Enemy_Battle_Name_lbl.Font = new Font("Segoe UI", 15.1636362F);
            Enemy_Battle_Name_lbl.Location = new Point(1097, 26);
            Enemy_Battle_Name_lbl.Name = "Enemy_Battle_Name_lbl";
            Enemy_Battle_Name_lbl.Size = new Size(211, 32);
            Enemy_Battle_Name_lbl.TabIndex = 1;
            Enemy_Battle_Name_lbl.Text = "EnemyBattleName";
            // 
            // Char_Battle_HP_lbl
            // 
            Char_Battle_HP_lbl.AutoSize = true;
            Char_Battle_HP_lbl.Font = new Font("Segoe UI", 15.1636362F);
            Char_Battle_HP_lbl.Location = new Point(30, 75);
            Char_Battle_HP_lbl.Name = "Char_Battle_HP_lbl";
            Char_Battle_HP_lbl.Size = new Size(154, 32);
            Char_Battle_HP_lbl.TabIndex = 2;
            Char_Battle_HP_lbl.Text = "CharBattleHP";
            // 
            // Enemy_Battle_HP_lbl
            // 
            Enemy_Battle_HP_lbl.AutoSize = true;
            Enemy_Battle_HP_lbl.Font = new Font("Segoe UI", 15.1636362F);
            Enemy_Battle_HP_lbl.Location = new Point(1131, 75);
            Enemy_Battle_HP_lbl.Name = "Enemy_Battle_HP_lbl";
            Enemy_Battle_HP_lbl.Size = new Size(177, 32);
            Enemy_Battle_HP_lbl.TabIndex = 3;
            Enemy_Battle_HP_lbl.Text = "EnemyBattleHP";
            // 
            // Start_fight_btn
            // 
            Start_fight_btn.Location = new Point(552, 261);
            Start_fight_btn.Name = "Start_fight_btn";
            Start_fight_btn.Size = new Size(168, 78);
            Start_fight_btn.TabIndex = 4;
            Start_fight_btn.Text = "Begin encounter";
            Start_fight_btn.UseVisualStyleBackColor = true;
            Start_fight_btn.Click += Start_fight_btn_Click;
            // 
            // LocationName_lbl
            // 
            LocationName_lbl.AutoSize = true;
            LocationName_lbl.Font = new Font("Segoe UI", 15.1636362F);
            LocationName_lbl.Location = new Point(552, 517);
            LocationName_lbl.Name = "LocationName_lbl";
            LocationName_lbl.Size = new Size(178, 32);
            LocationName_lbl.TabIndex = 5;
            LocationName_lbl.Text = "Location_Name";
            LocationName_lbl.Click += label1_Click;
            // 
            // Back_to_main_btn
            // 
            Back_to_main_btn.Location = new Point(12, 525);
            Back_to_main_btn.Name = "Back_to_main_btn";
            Back_to_main_btn.Size = new Size(55, 35);
            Back_to_main_btn.TabIndex = 6;
            Back_to_main_btn.Text = "Exit";
            Back_to_main_btn.UseVisualStyleBackColor = true;
            Back_to_main_btn.Click += Back_to_main_btn_Click;
            // 
            // Player_attack_btn
            // 
            Player_attack_btn.Location = new Point(30, 116);
            Player_attack_btn.Name = "Player_attack_btn";
            Player_attack_btn.Size = new Size(154, 33);
            Player_attack_btn.TabIndex = 7;
            Player_attack_btn.Text = "Attack";
            Player_attack_btn.UseVisualStyleBackColor = true;
            Player_attack_btn.Click += Player_attack_btn_Click;
            // 
            // Enemy_attack_btn
            // 
            Enemy_attack_btn.Location = new Point(1167, 116);
            Enemy_attack_btn.Name = "Enemy_attack_btn";
            Enemy_attack_btn.Size = new Size(141, 33);
            Enemy_attack_btn.TabIndex = 8;
            Enemy_attack_btn.Text = "Attack";
            Enemy_attack_btn.UseVisualStyleBackColor = true;
            Enemy_attack_btn.Click += Enemy_attack_btn_Click;
            // 
            // Player_TwoHanded_attack_btn
            // 
            Player_TwoHanded_attack_btn.Location = new Point(30, 155);
            Player_TwoHanded_attack_btn.Name = "Player_TwoHanded_attack_btn";
            Player_TwoHanded_attack_btn.Size = new Size(154, 33);
            Player_TwoHanded_attack_btn.TabIndex = 9;
            Player_TwoHanded_attack_btn.Text = "Two-handed Attack";
            Player_TwoHanded_attack_btn.UseVisualStyleBackColor = true;
            // 
            // VariousTests_lbl
            // 
            VariousTests_lbl.AutoSize = true;
            VariousTests_lbl.Font = new Font("Segoe UI", 12.1636362F);
            VariousTests_lbl.Location = new Point(340, 36);
            VariousTests_lbl.Name = "VariousTests_lbl";
            VariousTests_lbl.Size = new Size(52, 25);
            VariousTests_lbl.TabIndex = 11;
            VariousTests_lbl.Text = "Tests";
            // 
            // PerilousAct_CheckBox
            // 
            PerilousAct_CheckBox.AutoSize = true;
            PerilousAct_CheckBox.Location = new Point(30, 200);
            PerilousAct_CheckBox.Name = "PerilousAct_CheckBox";
            PerilousAct_CheckBox.Size = new Size(75, 23);
            PerilousAct_CheckBox.TabIndex = 12;
            PerilousAct_CheckBox.Text = "Perilous";
            PerilousAct_CheckBox.UseVisualStyleBackColor = true;
            PerilousAct_CheckBox.Visible = false;
            PerilousAct_CheckBox.CheckedChanged += PerilousAct_CheckBox_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(216, 177);
            label2.Name = "label2";
            label2.Size = new Size(45, 19);
            label2.TabIndex = 13;
            label2.Text = "label2";
            // 
            // ComboBox_CharacteristicTest
            // 
            ComboBox_CharacteristicTest.FormattingEnabled = true;
            ComboBox_CharacteristicTest.Location = new Point(204, 83);
            ComboBox_CharacteristicTest.Name = "ComboBox_CharacteristicTest";
            ComboBox_CharacteristicTest.Size = new Size(139, 27);
            ComboBox_CharacteristicTest.TabIndex = 14;
            ComboBox_CharacteristicTest.SelectedIndexChanged += ComboBox_CharacteristicTest_SelectedIndexChanged;
            // 
            // ComboBox_AbilitiesTest
            // 
            ComboBox_AbilitiesTest.FormattingEnabled = true;
            ComboBox_AbilitiesTest.Location = new Point(377, 83);
            ComboBox_AbilitiesTest.Name = "ComboBox_AbilitiesTest";
            ComboBox_AbilitiesTest.Size = new Size(139, 27);
            ComboBox_AbilitiesTest.TabIndex = 15;
            // 
            // Characteristics_testRoll_btn
            // 
            Characteristics_testRoll_btn.Location = new Point(230, 116);
            Characteristics_testRoll_btn.Name = "Characteristics_testRoll_btn";
            Characteristics_testRoll_btn.Size = new Size(86, 26);
            Characteristics_testRoll_btn.TabIndex = 16;
            Characteristics_testRoll_btn.Text = "Roll";
            Characteristics_testRoll_btn.UseVisualStyleBackColor = true;
            Characteristics_testRoll_btn.Click += Characteristics_testRoll_btn_Click;
            // 
            // Abilities_testRoll_btn
            // 
            Abilities_testRoll_btn.Location = new Point(403, 116);
            Abilities_testRoll_btn.Name = "Abilities_testRoll_btn";
            Abilities_testRoll_btn.Size = new Size(86, 26);
            Abilities_testRoll_btn.TabIndex = 17;
            Abilities_testRoll_btn.Text = "Roll";
            Abilities_testRoll_btn.UseVisualStyleBackColor = true;
            Abilities_testRoll_btn.Click += Abilities_testRoll_btn_Click;
            // 
            // LiftPenalties_btn
            // 
            LiftPenalties_btn.Location = new Point(216, 148);
            LiftPenalties_btn.Name = "LiftPenalties_btn";
            LiftPenalties_btn.Size = new Size(114, 26);
            LiftPenalties_btn.TabIndex = 18;
            LiftPenalties_btn.Text = "Lift penalties";
            LiftPenalties_btn.UseVisualStyleBackColor = true;
            LiftPenalties_btn.Click += LiftPenalties_btn_Click;
            // 
            // Penalty_lbl
            // 
            Penalty_lbl.AutoSize = true;
            Penalty_lbl.Location = new Point(231, 36);
            Penalty_lbl.Name = "Penalty_lbl";
            Penalty_lbl.Size = new Size(0, 19);
            Penalty_lbl.TabIndex = 19;
            // 
            // Rally_btn
            // 
            Rally_btn.Location = new Point(388, 148);
            Rally_btn.Name = "Rally_btn";
            Rally_btn.Size = new Size(114, 26);
            Rally_btn.TabIndex = 20;
            Rally_btn.Text = "Rally";
            Rally_btn.UseVisualStyleBackColor = true;
            Rally_btn.Click += Rally_btn_Click;
            // 
            // OpenInventory_btn
            // 
            OpenInventory_btn.Location = new Point(102, 194);
            OpenInventory_btn.Name = "OpenInventory_btn";
            OpenInventory_btn.Size = new Size(82, 29);
            OpenInventory_btn.TabIndex = 21;
            OpenInventory_btn.Text = "Inventory";
            OpenInventory_btn.UseVisualStyleBackColor = true;
            OpenInventory_btn.Click += OpenInventory_btn_Click;
            // 
            // BattleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1358, 572);
            Controls.Add(OpenInventory_btn);
            Controls.Add(Rally_btn);
            Controls.Add(Penalty_lbl);
            Controls.Add(LiftPenalties_btn);
            Controls.Add(Abilities_testRoll_btn);
            Controls.Add(Characteristics_testRoll_btn);
            Controls.Add(ComboBox_AbilitiesTest);
            Controls.Add(ComboBox_CharacteristicTest);
            Controls.Add(label2);
            Controls.Add(PerilousAct_CheckBox);
            Controls.Add(VariousTests_lbl);
            Controls.Add(Player_TwoHanded_attack_btn);
            Controls.Add(Enemy_attack_btn);
            Controls.Add(Player_attack_btn);
            Controls.Add(Back_to_main_btn);
            Controls.Add(LocationName_lbl);
            Controls.Add(Start_fight_btn);
            Controls.Add(Enemy_Battle_HP_lbl);
            Controls.Add(Char_Battle_HP_lbl);
            Controls.Add(Enemy_Battle_Name_lbl);
            Controls.Add(Char_Battle_Name_lbl);
            Name = "BattleForm";
            Text = "BattleForm";
            Load += BattleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Char_Battle_Name_lbl;
        private Label Enemy_Battle_Name_lbl;
        private Label Char_Battle_HP_lbl;
        private Label Enemy_Battle_HP_lbl;
        private Button Start_fight_btn;
        private Label LocationName_lbl;
        private Button Back_to_main_btn;
        private Button Player_attack_btn;
        private Button Enemy_attack_btn;
        private Button Player_TwoHanded_attack_btn;
        private Label VariousTests_lbl;
        private CheckBox PerilousAct_CheckBox;
        private Label label2;
        private ComboBox ComboBox_CharacteristicTest;
        private ComboBox ComboBox_AbilitiesTest;
        private Button Characteristics_testRoll_btn;
        private Button Abilities_testRoll_btn;
        private Button LiftPenalties_btn;
        private Label Penalty_lbl;
        private Button Rally_btn;
        private Button OpenInventory_btn;
    }
}