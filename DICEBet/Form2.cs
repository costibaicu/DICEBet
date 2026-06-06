using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DICEBet
{
    public partial class Form2 : Form
    {
        private List<Pariu> pariuri;
        private List<Meci> meciuri;

        public Form2(List<Pariu> pariuri, List<Meci> meciuri)
        {
            InitializeComponent();
            this.pariuri = pariuri;
            this.meciuri = meciuri;
            panelRezultat.Visible = false;
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            panelRezultat.Visible = false;

            if (txtIdPariu.Text.Trim() == "")
            {
                MessageBox.Show("Introduceti ID-ul pariului!", "DICEBet🎲",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(txtIdPariu.Text.Trim(), out id))
            {
                MessageBox.Show("ID invalid! Introduceti un numar.", "DICEBet",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // cautam pariul in lista dupa id introdus de utilizator
            Pariu gasit = null;
            foreach (Pariu p in pariuri)
                if (p.Id == id) { gasit = p; break; }

            if (gasit == null)
            {
                MessageBox.Show("Nu exista niciun pariu cu ID-ul " + id + "!",
                    "DICEBet🎲", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Meci meci = null;
            foreach (Meci m in meciuri)
                if (m.Id == gasit.MeciId) { meci = m; break; }

            lblParior.Text = "Parior: " + gasit.NumeParior;
            lblMeci.Text = "Meci: " + (meci != null ? meci.ToString() : "Meci #" + gasit.MeciId);
            lblTip.Text = "Selectie: " + gasit.TipPariu.ToString();
            lblSuma.Text = "Suma pariata: " + gasit.SumaPariata.ToString("F2") + " RON";
            lblCota.Text = "Cota: " + gasit.CotaAleasа.ToString("F2");
            lblCastig.Text = "Castig potential: " + gasit.CastigPotential.ToString("F2") + " RON";
            lblData.Text = "Data plasare: " + gasit.DataPlasare.ToString("dd/MM/yyyy HH:mm");

            if (gasit.Status == StatusPariu.Castigat)
            {
                lblStatus.Text = "CASTIGAT!";
                lblStatus.ForeColor = Color.FromArgb(30, 130, 76);
            }
            else if (gasit.Status == StatusPariu.Pierdut)
            {
                lblStatus.Text = "PIERDUT";
                lblStatus.ForeColor = Color.FromArgb(192, 57, 43);
            }
            else
            {
                lblStatus.Text = "In asteptare...";
                lblStatus.ForeColor = Color.FromArgb(100, 100, 100);
            }

            panelRezultat.Visible = true;
        }

        private void btnInchide_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNumar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9'
                || e.KeyChar == (char)8)
                e.Handled = false;
            else
                e.Handled = true;
        }
    }
}
