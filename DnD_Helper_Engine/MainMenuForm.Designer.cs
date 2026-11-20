namespace DnD_Helper_Engine
{
    partial class MainMenuForm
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
            label1 = new Label();
            Title_lbl = new Label();
            New_game_btn = new Button();
            Continue_game_btn = new Button();
            Add_char_btn = new Button();
            DeleteChar_btn = new Button();
            ViewChar_btn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(45, 19);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // Title_lbl
            // 
            Title_lbl.AutoSize = true;
            Title_lbl.Font = new Font("Gabriola", 25.1636353F, FontStyle.Bold);
            Title_lbl.Location = new Point(115, 50);
            Title_lbl.MaximumSize = new Size(400, 200);
            Title_lbl.Name = "Title_lbl";
            Title_lbl.Size = new Size(304, 71);
            Title_lbl.TabIndex = 1;
            Title_lbl.Text = "BB rpg helper engine";
            // 
            // New_game_btn
            // 
            New_game_btn.Font = new Font("Segoe UI", 14F);
            New_game_btn.Location = new Point(177, 159);
            New_game_btn.MaximumSize = new Size(500, 500);
            New_game_btn.MinimumSize = new Size(2, 5);
            New_game_btn.Name = "New_game_btn";
            New_game_btn.Size = new Size(186, 53);
            New_game_btn.TabIndex = 2;
            New_game_btn.Text = "New Campaign";
            New_game_btn.UseVisualStyleBackColor = true;
            New_game_btn.Click += New_game_btn_Click;
            // 
            // Continue_game_btn
            // 
            Continue_game_btn.Font = new Font("Segoe UI", 14F);
            Continue_game_btn.Location = new Point(177, 235);
            Continue_game_btn.MaximumSize = new Size(500, 500);
            Continue_game_btn.MinimumSize = new Size(2, 5);
            Continue_game_btn.Name = "Continue_game_btn";
            Continue_game_btn.Size = new Size(186, 53);
            Continue_game_btn.TabIndex = 4;
            Continue_game_btn.Text = "Continue";
            Continue_game_btn.UseVisualStyleBackColor = true;
            Continue_game_btn.Click += Continue_game_btn_Click;
            // 
            // Add_char_btn
            // 
            Add_char_btn.Font = new Font("Segoe UI", 14F);
            Add_char_btn.Location = new Point(177, 403);
            Add_char_btn.MaximumSize = new Size(500, 500);
            Add_char_btn.MinimumSize = new Size(2, 5);
            Add_char_btn.Name = "Add_char_btn";
            Add_char_btn.Size = new Size(186, 53);
            Add_char_btn.TabIndex = 3;
            Add_char_btn.Text = "Add Character";
            Add_char_btn.UseVisualStyleBackColor = true;
            Add_char_btn.Click += Add_char_btn_Click;
            // 
            // DeleteChar_btn
            // 
            DeleteChar_btn.Font = new Font("Segoe UI", 14F);
            DeleteChar_btn.Location = new Point(177, 462);
            DeleteChar_btn.MaximumSize = new Size(500, 500);
            DeleteChar_btn.MinimumSize = new Size(2, 5);
            DeleteChar_btn.Name = "DeleteChar_btn";
            DeleteChar_btn.Size = new Size(186, 53);
            DeleteChar_btn.TabIndex = 5;
            DeleteChar_btn.Text = "Delete Character";
            DeleteChar_btn.UseVisualStyleBackColor = true;
            DeleteChar_btn.Click += DeleteChar_btn_Click;
            // 
            // ViewChar_btn
            // 
            ViewChar_btn.Font = new Font("Segoe UI", 14F);
            ViewChar_btn.Location = new Point(177, 521);
            ViewChar_btn.MaximumSize = new Size(500, 500);
            ViewChar_btn.MinimumSize = new Size(2, 5);
            ViewChar_btn.Name = "ViewChar_btn";
            ViewChar_btn.Size = new Size(186, 53);
            ViewChar_btn.TabIndex = 6;
            ViewChar_btn.Text = "View Characters";
            ViewChar_btn.UseVisualStyleBackColor = true;
            ViewChar_btn.Click += ViewChar_btn_Click;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(555, 640);
            Controls.Add(ViewChar_btn);
            Controls.Add(DeleteChar_btn);
            Controls.Add(Continue_game_btn);
            Controls.Add(Add_char_btn);
            Controls.Add(New_game_btn);
            Controls.Add(Title_lbl);
            Controls.Add(label1);
            Name = "MainMenuForm";
            Text = "MainMenuForm";
            Load += MainMenuForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label Title_lbl;
        private Button New_game_btn;
        private Button Continue_game_btn;
        private Button Add_char_btn;
        private Button DeleteChar_btn;
        private Button ViewChar_btn;
    }
}