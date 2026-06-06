namespace DICEBet
{
    partial class Form3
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.clasamentUC2 = new DICEBetControls.ClasamentUC();
            this.clasamentUC1 = new DICEBetControls.ClasamentUC();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(107, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(360, 38);
            this.label1.TabIndex = 2;
            this.label1.Text = "Top pariori - Total castigat";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(693, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(334, 38);
            this.label2.TabIndex = 3;
            this.label2.Text = "Top pariori - Total Pariat";
            // 
            // clasamentUC2
            // 
            this.clasamentUC2.Location = new System.Drawing.Point(650, 87);
            this.clasamentUC2.Name = "clasamentUC2";
            this.clasamentUC2.Size = new System.Drawing.Size(429, 471);
            this.clasamentUC2.Tabela = null;
            this.clasamentUC2.TabIndex = 1;
            // 
            // clasamentUC1
            // 
            this.clasamentUC1.Location = new System.Drawing.Point(85, 87);
            this.clasamentUC1.Name = "clasamentUC1";
            this.clasamentUC1.Size = new System.Drawing.Size(429, 471);
            this.clasamentUC1.Tabela = null;
            this.clasamentUC1.TabIndex = 0;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1187, 625);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.clasamentUC2);
            this.Controls.Add(this.clasamentUC1);
            this.Name = "Form3";
            this.Text = "DICEBet - Clasamente";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DICEBetControls.ClasamentUC clasamentUC1;
        private DICEBetControls.ClasamentUC clasamentUC2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}