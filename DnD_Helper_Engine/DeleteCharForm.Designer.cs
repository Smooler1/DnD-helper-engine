namespace DnD_Helper_Engine
{
    partial class DeleteCharForm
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            DeleteChar = new Label();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(110, 87);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(328, 650);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // DeleteChar
            // 
            DeleteChar.AutoSize = true;
            DeleteChar.Font = new Font("Segoe UI", 23F);
            DeleteChar.Location = new Point(80, 10);
            DeleteChar.Name = "DeleteChar";
            DeleteChar.Size = new Size(280, 48);
            DeleteChar.TabIndex = 2;
            DeleteChar.Text = "Delete character";
            // 
            // DeleteCharForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 676);
            Controls.Add(DeleteChar);
            Controls.Add(flowLayoutPanel1);
            Name = "DeleteCharForm";
            Text = "DeleteCharForm";
            Load += DeleteCharForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private FlowLayoutPanel flowLayoutPanel1;
        private Label DeleteChar;
    }
}