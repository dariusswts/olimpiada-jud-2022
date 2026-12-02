namespace jud_2022
{
    partial class AdaugaMasurare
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
            this.lblValoare = new System.Windows.Forms.Label();
            this.txtValoare = new System.Windows.Forms.TextBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblValoare
            // 
            this.lblValoare.AutoSize = true;
            this.lblValoare.Location = new System.Drawing.Point(160, 118);
            this.lblValoare.Name = "lblValoare";
            this.lblValoare.Size = new System.Drawing.Size(92, 13);
            this.lblValoare.TabIndex = 0;
            this.lblValoare.Text = "Valoare masurare:";
            // 
            // txtValoare
            // 
            this.txtValoare.Location = new System.Drawing.Point(258, 115);
            this.txtValoare.Name = "txtValoare";
            this.txtValoare.Size = new System.Drawing.Size(176, 20);
            this.txtValoare.TabIndex = 1;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(236, 196);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(75, 23);
            this.btnAdauga.TabIndex = 2;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            // 
            // AdaugaMasurare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.txtValoare);
            this.Controls.Add(this.lblValoare);
            this.Name = "AdaugaMasurare";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdaugaMasurare";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblValoare;
        private System.Windows.Forms.TextBox txtValoare;
        private System.Windows.Forms.Button btnAdauga;
    }
}