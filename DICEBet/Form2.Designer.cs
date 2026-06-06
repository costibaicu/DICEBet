namespace DICEBet
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitlu = new System.Windows.Forms.Label();
            this.lblIntroducere = new System.Windows.Forms.Label();
            this.txtIdPariu = new System.Windows.Forms.TextBox();
            this.btnCauta = new System.Windows.Forms.Button();
            this.panelRezultat = new System.Windows.Forms.Panel();
            this.lblStatusTitlu = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblParior = new System.Windows.Forms.Label();
            this.lblMeci = new System.Windows.Forms.Label();
            this.lblTip = new System.Windows.Forms.Label();
            this.lblSuma = new System.Windows.Forms.Label();
            this.lblCota = new System.Windows.Forms.Label();
            this.lblCastig = new System.Windows.Forms.Label();
            this.lblData = new System.Windows.Forms.Label();
            this.btnInchide = new System.Windows.Forms.Button();
            this.lblAvertisment = new System.Windows.Forms.Label();
            this.panelRezultat.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitlu
            // 
            this.lblTitlu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitlu.ForeColor = System.Drawing.Color.White;
            this.lblTitlu.Location = new System.Drawing.Point(0, 0);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(480, 55);
            this.lblTitlu.TabIndex = 0;
            this.lblTitlu.Text = "Verificare Bilet";
            this.lblTitlu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIntroducere
            // 
            this.lblIntroducere.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIntroducere.Location = new System.Drawing.Point(30, 75);
            this.lblIntroducere.Name = "lblIntroducere";
            this.lblIntroducere.Size = new System.Drawing.Size(180, 30);
            this.lblIntroducere.TabIndex = 1;
            this.lblIntroducere.Text = "ID Pariu:";
            this.lblIntroducere.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtIdPariu
            // 
            this.txtIdPariu.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtIdPariu.Location = new System.Drawing.Point(220, 75);
            this.txtIdPariu.MaxLength = 10;
            this.txtIdPariu.Name = "txtIdPariu";
            this.txtIdPariu.Size = new System.Drawing.Size(100, 32);
            this.txtIdPariu.TabIndex = 0;
            this.txtIdPariu.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumar_KeyPress);
            // 
            // btnCauta
            // 
            this.btnCauta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCauta.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCauta.FlatAppearance.BorderSize = 2;
            this.btnCauta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCauta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCauta.ForeColor = System.Drawing.Color.White;
            this.btnCauta.Location = new System.Drawing.Point(335, 73);
            this.btnCauta.Name = "btnCauta";
            this.btnCauta.Size = new System.Drawing.Size(110, 34);
            this.btnCauta.TabIndex = 1;
            this.btnCauta.Text = "Cauta";
            this.btnCauta.UseVisualStyleBackColor = false;
            this.btnCauta.Click += new System.EventHandler(this.btnCauta_Click);
            // 
            // panelRezultat
            // 
            this.panelRezultat.Controls.Add(this.lblStatusTitlu);
            this.panelRezultat.Controls.Add(this.lblStatus);
            this.panelRezultat.Controls.Add(this.lblParior);
            this.panelRezultat.Controls.Add(this.lblMeci);
            this.panelRezultat.Controls.Add(this.lblTip);
            this.panelRezultat.Controls.Add(this.lblSuma);
            this.panelRezultat.Controls.Add(this.lblCota);
            this.panelRezultat.Controls.Add(this.lblCastig);
            this.panelRezultat.Controls.Add(this.lblData);
            this.panelRezultat.Location = new System.Drawing.Point(20, 125);
            this.panelRezultat.Name = "panelRezultat";
            this.panelRezultat.Size = new System.Drawing.Size(440, 270);
            this.panelRezultat.TabIndex = 2;
            // 
            // lblStatusTitlu
            // 
            this.lblStatusTitlu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusTitlu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStatusTitlu.Location = new System.Drawing.Point(10, 10);
            this.lblStatusTitlu.Name = "lblStatusTitlu";
            this.lblStatusTitlu.Size = new System.Drawing.Size(420, 20);
            this.lblStatusTitlu.TabIndex = 0;
            this.lblStatusTitlu.Text = "Status bilet:";
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(10, 30);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(420, 45);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblParior
            // 
            this.lblParior.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblParior.Location = new System.Drawing.Point(10, 85);
            this.lblParior.Name = "lblParior";
            this.lblParior.Size = new System.Drawing.Size(420, 22);
            this.lblParior.TabIndex = 2;
            this.lblParior.Text = "Parior: ";
            // 
            // lblMeci
            // 
            this.lblMeci.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMeci.Location = new System.Drawing.Point(10, 110);
            this.lblMeci.Name = "lblMeci";
            this.lblMeci.Size = new System.Drawing.Size(420, 22);
            this.lblMeci.TabIndex = 3;
            this.lblMeci.Text = "Meci: ";
            // 
            // lblTip
            // 
            this.lblTip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTip.Location = new System.Drawing.Point(10, 135);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(420, 22);
            this.lblTip.TabIndex = 4;
            this.lblTip.Text = "Selectie: ";
            // 
            // lblSuma
            // 
            this.lblSuma.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSuma.Location = new System.Drawing.Point(10, 160);
            this.lblSuma.Name = "lblSuma";
            this.lblSuma.Size = new System.Drawing.Size(420, 22);
            this.lblSuma.TabIndex = 5;
            this.lblSuma.Text = "Suma pariata: ";
            // 
            // lblCota
            // 
            this.lblCota.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCota.Location = new System.Drawing.Point(10, 185);
            this.lblCota.Name = "lblCota";
            this.lblCota.Size = new System.Drawing.Size(420, 22);
            this.lblCota.TabIndex = 6;
            this.lblCota.Text = "Cota: ";
            // 
            // lblCastig
            // 
            this.lblCastig.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCastig.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.lblCastig.Location = new System.Drawing.Point(10, 210);
            this.lblCastig.Name = "lblCastig";
            this.lblCastig.Size = new System.Drawing.Size(420, 22);
            this.lblCastig.TabIndex = 7;
            this.lblCastig.Text = "Castig potential: ";
            // 
            // lblData
            // 
            this.lblData.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblData.ForeColor = System.Drawing.Color.Gray;
            this.lblData.Location = new System.Drawing.Point(10, 240);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(420, 20);
            this.lblData.TabIndex = 8;
            this.lblData.Text = "Data plasare: ";
            // 
            // btnInchide
            // 
            this.btnInchide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnInchide.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnInchide.FlatAppearance.BorderSize = 2;
            this.btnInchide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInchide.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInchide.ForeColor = System.Drawing.Color.White;
            this.btnInchide.Location = new System.Drawing.Point(170, 410);
            this.btnInchide.Name = "btnInchide";
            this.btnInchide.Size = new System.Drawing.Size(140, 36);
            this.btnInchide.TabIndex = 2;
            this.btnInchide.Text = "Inchide";
            this.btnInchide.UseVisualStyleBackColor = false;
            this.btnInchide.Click += new System.EventHandler(this.btnInchide_Click);
            // 
            // lblAvertisment
            // 
            this.lblAvertisment.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAvertisment.ForeColor = System.Drawing.Color.Gray;
            this.lblAvertisment.Location = new System.Drawing.Point(0, 455);
            this.lblAvertisment.Name = "lblAvertisment";
            this.lblAvertisment.Size = new System.Drawing.Size(480, 18);
            this.lblAvertisment.TabIndex = 3;
            this.lblAvertisment.Text = "18+ | Pariaza responsabil! Jocul de noroc poate crea dependenta.";
            this.lblAvertisment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(480, 480);
            this.Controls.Add(this.lblTitlu);
            this.Controls.Add(this.lblIntroducere);
            this.Controls.Add(this.txtIdPariu);
            this.Controls.Add(this.btnCauta);
            this.Controls.Add(this.panelRezultat);
            this.Controls.Add(this.btnInchide);
            this.Controls.Add(this.lblAvertisment);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DICEBet - Verificare Bilet";
            this.panelRezultat.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label lblIntroducere;
        private System.Windows.Forms.TextBox txtIdPariu;
        private System.Windows.Forms.Button btnCauta;
        private System.Windows.Forms.Panel panelRezultat;
        private System.Windows.Forms.Label lblStatusTitlu;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblParior;
        private System.Windows.Forms.Label lblMeci;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.Label lblSuma;
        private System.Windows.Forms.Label lblCota;
        private System.Windows.Forms.Label lblCastig;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.Button btnInchide;
        private System.Windows.Forms.Label lblAvertisment;
    }
}
