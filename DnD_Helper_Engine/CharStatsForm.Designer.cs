namespace DnD_Helper_Engine
{
    partial class CharStatsForm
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
            statsName_lbl = new Label();
            statsCharacteristics_lbl = new Label();
            statsAbilities = new Label();
            statsHP = new Label();
            statsWeapon = new Label();
            statsArmor = new Label();
            Edit_btn = new Button();
            SuspendLayout();
            // 
            // statsName_lbl
            // 
            statsName_lbl.AutoSize = true;
            statsName_lbl.Font = new Font("Segoe UI", 12.5F);
            statsName_lbl.Location = new Point(30, 50);
            statsName_lbl.Name = "statsName_lbl";
            statsName_lbl.Size = new Size(64, 28);
            statsName_lbl.TabIndex = 0;
            statsName_lbl.Text = "Name";
            // 
            // statsCharacteristics_lbl
            // 
            statsCharacteristics_lbl.AutoSize = true;
            statsCharacteristics_lbl.Font = new Font("Segoe UI", 12.5F);
            statsCharacteristics_lbl.Location = new Point(30, 130);
            statsCharacteristics_lbl.Name = "statsCharacteristics_lbl";
            statsCharacteristics_lbl.Size = new Size(137, 28);
            statsCharacteristics_lbl.TabIndex = 1;
            statsCharacteristics_lbl.Text = "Characteristics";
            // 
            // statsAbilities
            // 
            statsAbilities.AutoSize = true;
            statsAbilities.Font = new Font("Segoe UI", 12.5F);
            statsAbilities.Location = new Point(220, 130);
            statsAbilities.Name = "statsAbilities";
            statsAbilities.Size = new Size(82, 28);
            statsAbilities.TabIndex = 2;
            statsAbilities.Text = "Abilities";
            // 
            // statsHP
            // 
            statsHP.AutoSize = true;
            statsHP.Font = new Font("Segoe UI", 12.5F);
            statsHP.Location = new Point(175, 50);
            statsHP.Name = "statsHP";
            statsHP.Size = new Size(46, 28);
            statsHP.TabIndex = 3;
            statsHP.Text = "HP: ";
            // 
            // statsWeapon
            // 
            statsWeapon.AutoSize = true;
            statsWeapon.Font = new Font("Segoe UI", 12.5F);
            statsWeapon.Location = new Point(448, 130);
            statsWeapon.Name = "statsWeapon";
            statsWeapon.Size = new Size(85, 28);
            statsWeapon.TabIndex = 4;
            statsWeapon.Text = "Weapon";
            // 
            // statsArmor
            // 
            statsArmor.AutoSize = true;
            statsArmor.Font = new Font("Segoe UI", 12.5F);
            statsArmor.Location = new Point(448, 206);
            statsArmor.Name = "statsArmor";
            statsArmor.Size = new Size(68, 28);
            statsArmor.TabIndex = 5;
            statsArmor.Text = "Armor";
            statsArmor.Click += label1_Click;
            // 
            // Edit_btn
            // 
            Edit_btn.Location = new Point(592, 37);
            Edit_btn.Name = "Edit_btn";
            Edit_btn.Size = new Size(138, 54);
            Edit_btn.TabIndex = 6;
            Edit_btn.Text = "Edit character";
            Edit_btn.UseVisualStyleBackColor = true;
            Edit_btn.Click += Edit_btn_Click;
            // 
            // CharStatsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 623);
            Controls.Add(Edit_btn);
            Controls.Add(statsArmor);
            Controls.Add(statsWeapon);
            Controls.Add(statsHP);
            Controls.Add(statsAbilities);
            Controls.Add(statsCharacteristics_lbl);
            Controls.Add(statsName_lbl);
            Name = "CharStatsForm";
            Text = "CharStatsForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label statsName_lbl;
        private Label statsCharacteristics_lbl;
        private Label statsAbilities;
        private Label statsHP;
        private Label statsWeapon;
        private Label statsArmor;
        private Button Edit_btn;
    }
}