namespace Calculo1a100_ao_quadrado
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lsbMostra = new ListBox();
            btnFor = new Button();
            btnWhile = new Button();
            btnDoWhile = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(146, 49);
            label1.Name = "label1";
            label1.Size = new Size(266, 25);
            label1.TabIndex = 0;
            label1.Text = "Calculo 1 a 100 ao quadrado";
            // 
            // lsbMostra
            // 
            lsbMostra.FormattingEnabled = true;
            lsbMostra.Location = new Point(210, 106);
            lsbMostra.Name = "lsbMostra";
            lsbMostra.Size = new Size(156, 184);
            lsbMostra.TabIndex = 1;
            // 
            // btnFor
            // 
            btnFor.Location = new Point(54, 215);
            btnFor.Name = "btnFor";
            btnFor.Size = new Size(80, 41);
            btnFor.TabIndex = 2;
            btnFor.Text = "For";
            btnFor.UseVisualStyleBackColor = true;
            btnFor.Click += btnFor_Click;
            // 
            // btnWhile
            // 
            btnWhile.Location = new Point(54, 72);
            btnWhile.Name = "btnWhile";
            btnWhile.Size = new Size(80, 41);
            btnWhile.TabIndex = 3;
            btnWhile.Text = "While";
            btnWhile.UseVisualStyleBackColor = true;
            btnWhile.Click += btnWhile_Click;
            // 
            // btnDoWhile
            // 
            btnDoWhile.Location = new Point(54, 145);
            btnDoWhile.Name = "btnDoWhile";
            btnDoWhile.Size = new Size(80, 41);
            btnDoWhile.TabIndex = 4;
            btnDoWhile.Text = "DoWhile";
            btnDoWhile.UseVisualStyleBackColor = true;
            btnDoWhile.Click += btnDoWhile_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 450);
            Controls.Add(btnDoWhile);
            Controls.Add(btnWhile);
            Controls.Add(btnFor);
            Controls.Add(lsbMostra);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lsbMostra;
        private Button btnFor;
        private Button btnWhile;
        private Button btnDoWhile;
    }
}
