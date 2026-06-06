using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace DICEBet
{
    public partial class Form1 : Form
    {
        private List<Meci> meciuri = new List<Meci>();
        private List<Pariu> pariuri = new List<Pariu>();
        private List<Utilizator> utilizatori = new List<Utilizator>();
        private int nextMeciId = 1;
        private int nextPariuId = 1;
        private int nextUtilId = 1;
        string connString;

        private readonly string[] mesajeResponsabile = {
            "Pariaza responsabil! Jocul de noroc poate crea dependenta.",
            "Interzis persoanelor sub 18 ani!",
            "Nu paria mai mult decat iti permiti sa pierzi.",
            "Pastrati-va calmul - statistica nu te iubeste neaparat.",
            "18+ | Linia Verde Joc Responsabil: 0800 800 099",
            "DICEBet - unde cotele sunt reale, dar norocul... mai putin.",
        };

        // documentatie Timer Windows Forms
        // https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.timer 
        private Random rnd = new Random();
        private Timer mesajTimer;

        public Form1()
        {
            InitializeComponent();
            connString = "Provider=Microsoft.ACE.OLEDB.12.0; Data Source=BD.accdb";
            IncarcaDate();
            PopuleazaListaMeciuri();
            PopuleazaListaPariuri();
            PopuleazaListaUtilizatori();
            PopuleazaComboSport();
            PopuleazaComboTipPariu();
            PopuleazaComboMeciPariu();
            StartMesajTimer();
            listBoxFavorite.Items.Add("-- Trage meciuri aici --");
            this.KeyPreview = true; 
            this.KeyDown += new KeyEventHandler(Form1_KeyDown);
        }

        private void PopuleazaListaMeciuri()
        {
            listViewMeciuri.Items.Clear();
            foreach (var m in meciuri)
            {
                var item = new ListViewItem(m.Id.ToString());
                item.SubItems.Add(m.EchipaAcasa);
                item.SubItems.Add(m.EchipaOaspete);
                item.SubItems.Add(m.Sport.ToString());
                item.SubItems.Add(m.DataMeci.ToString("dd/MM/yyyy"));
                item.SubItems.Add(m.CotaEchipaAcasa.ToString("F2"));
                item.SubItems.Add(m.CotaEgal.ToString("F2"));
                item.SubItems.Add(m.CotaEchipaOaspete.ToString("F2"));
                item.SubItems.Add(m.EsteActiv ? "Activ" : "Inchis");
                item.Tag = m;
                listViewMeciuri.Items.Add(item);
            }
        }

        private void PopuleazaListaPariuri()
        {
            listViewPariuri.Items.Clear();
            foreach (var p in pariuri)
            {
                Meci meci = null;
                foreach (Meci m in meciuri)
                    if (m.Id == p.MeciId) { meci = m; break; }
                var item = new ListViewItem(p.Id.ToString());
                item.SubItems.Add(p.NumeParior);
                item.SubItems.Add(meci != null ? meci.ToString() : $"Meci #{p.MeciId}");
                item.SubItems.Add(p.TipPariu.ToString());
                item.SubItems.Add(p.SumaPariata.ToString("F2") + " RON");
                item.SubItems.Add(p.CotaAleasа.ToString("F2"));
                item.SubItems.Add(p.CastigPotential.ToString("F2") + " RON");
                item.SubItems.Add(p.Status.ToString());
                item.Tag = p;
                listViewPariuri.Items.Add(item);
            }
        }

        private void PopuleazaListaUtilizatori()
        {
            listViewUtilizatori.Items.Clear();
            foreach (var u in utilizatori)
            {
                var item = new ListViewItem(u.Id.ToString());
                item.SubItems.Add(u.Nume);
                item.SubItems.Add(u.Email);
                item.SubItems.Add(u.Sold.ToString("F2") + " RON");
                item.SubItems.Add(u.NrPariuri(pariuri).ToString());
                item.SubItems.Add(u.TotalCastigat(pariuri).ToString("F2") + " RON");
                item.SubItems.Add(u.TotalPierdut(pariuri).ToString("F2") + " RON");
                item.SubItems.Add(u.DataInregistrare.ToString("dd/MM/yyyy"));
                item.Tag = u;
                listViewUtilizatori.Items.Add(item);
            }
        }

        private void PopuleazaComboSport() => comboSport.DataSource = Enum.GetValues(typeof(Sport));

        private void PopuleazaComboTipPariu() => comboTipPariu.DataSource = Enum.GetValues(typeof(TipPariu));

        private void PopuleazaComboMeciPariu()
        {
            comboMeciPariu.DataSource = null;
            List<Meci> active = new List<Meci>();
            foreach (Meci m in meciuri)
                if (m.EsteActiv) active.Add(m);
            comboMeciPariu.DataSource = null;
            comboMeciPariu.DataSource = active;
        }

        // timer care schimba mesajul din status bar la fiecare 5 secunde
        //https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.timer
        private void StartMesajTimer()
        {
            mesajTimer = new Timer();
            mesajTimer.Interval = 5000;
            mesajTimer.Tick += (s, e) => statusLabel.Text = mesajeResponsabile[rnd.Next(mesajeResponsabile.Length)];
            mesajTimer.Start();
            statusLabel.Text = mesajeResponsabile[0];
        }

        private void txtDataMeci_Enter(object sender, EventArgs e)
        {
            if (txtDataMeci.Text == "dd/MM/yyyy HH:mm")
            {
                txtDataMeci.Text = "";
                txtDataMeci.ForeColor = Color.Black;
            }
        }

        private void txtDataMeci_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDataMeci.Text))
            {
                txtDataMeci.Text = "dd/MM/yyyy HH:mm";
                txtDataMeci.ForeColor = Color.Gray;
            }
        }

        private void IncarcaDate()
        {
            meciuri = new List<Meci>();
            pariuri = new List<Pariu>();
            utilizatori = new List<Utilizator>();

            OleDbConnection conexiune = new OleDbConnection(connString);

            OleDbDataAdapter adaptor = new OleDbDataAdapter("SELECT * FROM meciuri", conexiune);
            DataSet dataSet = new DataSet();
            adaptor.Fill(dataSet, "meciuri");
            DataTable tabelaMeciuri = dataSet.Tables["meciuri"];
            foreach (DataRow linie in tabelaMeciuri.Rows)
            {
                Meci m = new Meci(
                    Convert.ToInt32(linie["ID"]),
                    linie["echipaAcasa"].ToString(),
                    linie["echipaOaspete"].ToString(),
                    (Sport)Enum.Parse(typeof(Sport), linie["sport"].ToString()),
                    Convert.ToDateTime(linie["dataMeci"]),
                    Convert.ToDouble(linie["cotaEchipaAcasa"]),
                    Convert.ToDouble(linie["cotaEgal"]),
                    Convert.ToDouble(linie["cotaEchipaOaspete"])
                );
                m.EsteActiv = linie["esteActiv"].ToString() != "0";
                meciuri.Add(m);
            }

            OleDbDataAdapter adaptorPariuri = new OleDbDataAdapter("SELECT * FROM pariuri", conexiune);
            DataSet dataSetPariuri = new DataSet();
            adaptorPariuri.Fill(dataSetPariuri, "pariuri");
            DataTable tabelaPariuri = dataSetPariuri.Tables["pariuri"];
            foreach (DataRow linie in tabelaPariuri.Rows)
            {
                Pariu p = new Pariu(
                    Convert.ToInt32(linie["ID"]),
                    linie["numeParior"].ToString(),
                    Convert.ToInt32(linie["meciId"]),
                    (TipPariu)Enum.Parse(typeof(TipPariu), linie["tipPariu"].ToString()),
                    Convert.ToDouble(linie["sumaPariata"]),
                    Convert.ToDouble(linie["cotaAleasa"])
                );
                p.Status = (StatusPariu)Enum.Parse(typeof(StatusPariu), linie["status"].ToString());
                p.DataPlasare = Convert.ToDateTime(linie["dataPlasare"]);
                pariuri.Add(p);
            }

            OleDbDataAdapter adaptorUtil = new OleDbDataAdapter("SELECT * FROM utilizatori", conexiune);
            DataSet dataSetUtil = new DataSet();
            adaptorUtil.Fill(dataSetUtil, "utilizatori");
            DataTable tabelaUtil = dataSetUtil.Tables["utilizatori"];
            foreach (DataRow linie in tabelaUtil.Rows)
            {
                Utilizator u = new Utilizator(
                    Convert.ToInt32(linie["ID"]),
                    linie["nume"].ToString(),
                    linie["email"].ToString(),
                    Convert.ToDouble(linie["sold"])
                );
                u.DataInregistrare = Convert.ToDateTime(linie["dataInregistrare"]);
                utilizatori.Add(u);
            }

            nextMeciId = 1;
            foreach (Meci m in meciuri)
                if (m.Id >= nextMeciId) nextMeciId = m.Id + 1;
            nextPariuId = 1;
            foreach (Pariu p in pariuri)
                if (p.Id >= nextPariuId) nextPariuId = p.Id + 1;
            nextUtilId = 1;
            foreach (Utilizator u in utilizatori)
                if (u.Id >= nextUtilId) nextUtilId = u.Id + 1;
        }

        private void SalveazaToate()
        {
            OleDbConnection conexiune = new OleDbConnection(connString);
            try
            {
                conexiune.Open();
                OleDbCommand comanda = new OleDbCommand();
                comanda.Connection = conexiune;

                comanda.CommandText = "DELETE FROM meciuri";
                comanda.ExecuteNonQuery();
                foreach (Meci m in meciuri)
                {
                    comanda.CommandText = "INSERT INTO meciuri (echipaAcasa, echipaOaspete, sport, dataMeci, cotaEchipaAcasa, cotaEgal, cotaEchipaOaspete, esteActiv, ID) VALUES(?,?,?,?,?,?,?,?,?)";
                    comanda.Parameters.Clear();
                    comanda.Parameters.Add("echipaAcasa", OleDbType.Char, 50).Value = m.EchipaAcasa;
                    comanda.Parameters.Add("echipaOaspete", OleDbType.Char, 50).Value = m.EchipaOaspete;
                    comanda.Parameters.Add("sport", OleDbType.Char, 20).Value = m.Sport.ToString();
                    comanda.Parameters.Add("dataMeci", OleDbType.DBTimeStamp).Value = m.DataMeci;
                    comanda.Parameters.Add("cotaEchipaAcasa", OleDbType.Double).Value = m.CotaEchipaAcasa;
                    comanda.Parameters.Add("cotaEgal", OleDbType.Double).Value = m.CotaEgal;
                    comanda.Parameters.Add("cotaEchipaOaspete", OleDbType.Double).Value = m.CotaEchipaOaspete;
                    comanda.Parameters.Add("esteActiv", OleDbType.Integer).Value = m.EsteActiv ? 1 : 0;
                    comanda.Parameters.Add("ID", OleDbType.Integer).Value = m.Id;
                    comanda.ExecuteNonQuery();
                }

                comanda.CommandText = "DELETE FROM pariuri";
                comanda.Parameters.Clear();
                comanda.ExecuteNonQuery();
                foreach (Pariu p in pariuri)
                {
                    comanda.CommandText = "INSERT INTO pariuri (numeParior, meciId, tipPariu, sumaPariata, cotaAleasa, status, dataPlasare, ID) VALUES(?,?,?,?,?,?,?,?)";
                    comanda.Parameters.Clear();
                    comanda.Parameters.Add("numeParior", OleDbType.Char, 50).Value = p.NumeParior;
                    comanda.Parameters.Add("meciId", OleDbType.Integer).Value = p.MeciId;
                    comanda.Parameters.Add("tipPariu", OleDbType.Char, 20).Value = p.TipPariu.ToString();
                    comanda.Parameters.Add("sumaPariata", OleDbType.Double).Value = p.SumaPariata;
                    comanda.Parameters.Add("cotaAleasa", OleDbType.Double).Value = p.CotaAleasа;
                    comanda.Parameters.Add("status", OleDbType.Char, 20).Value = p.Status.ToString();
                    comanda.Parameters.Add("dataPlasare", OleDbType.Date).Value = p.DataPlasare;
                    comanda.Parameters.Add("ID", OleDbType.Integer).Value = p.Id;
                    comanda.ExecuteNonQuery();
                }

                comanda.CommandText = "DELETE FROM utilizatori";
                comanda.Parameters.Clear();
                comanda.ExecuteNonQuery();
                foreach (Utilizator u in utilizatori)
                {
                    comanda.CommandText = "INSERT INTO utilizatori (nume, email, sold, dataInregistrare, esteActiv, ID) VALUES(?,?,?,?,?,?)";
                    comanda.Parameters.Clear();
                    comanda.Parameters.Add("nume", OleDbType.Char, 50).Value = u.Nume;
                    comanda.Parameters.Add("email", OleDbType.Char, 100).Value = u.Email;
                    comanda.Parameters.Add("sold", OleDbType.Double).Value = u.Sold;
                    comanda.Parameters.Add("dataInregistrare", OleDbType.DBTimeStamp).Value = u.DataInregistrare;
                    comanda.Parameters.Add("esteActiv", OleDbType.Integer).Value = u.EsteActiv ? 1 : 0;
                    comanda.Parameters.Add("ID", OleDbType.Integer).Value = u.Id;
                    comanda.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.StackTrace);
            }
            finally
            {
                conexiune.Close();
            }
        }

        private bool ValideazaMeci(out string eroare)
        {
            eroare = "";

            if (string.IsNullOrWhiteSpace(txtEchipaAcasa.Text))
            { eroare = "Completeaza echipa de acasa!"; txtEchipaAcasa.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtEchipaOaspete.Text))
            { eroare = "Completeaza echipa oaspete!"; txtEchipaOaspete.Focus(); return false; }

            if (txtEchipaAcasa.Text.Trim().Equals(txtEchipaOaspete.Text.Trim(), StringComparison.OrdinalIgnoreCase))
            { eroare = "Echipele nu pot fi identice!"; txtEchipaOaspete.Focus(); return false; }

            if (!double.TryParse(txtCotaAcasa.Text, out double cA) || cA < 1.01)
            { eroare = "Cota echipa acasa invalida (minim 1.01)!"; txtCotaAcasa.Focus(); return false; }

            if (!double.TryParse(txtCotaEgal.Text, out double cE) || cE < 1.01)
            { eroare = "Cota egal invalida (minim 1.01)!"; txtCotaEgal.Focus(); return false; }

            if (!double.TryParse(txtCotaOaspete.Text, out double cO) || cO < 1.01)
            { eroare = "Cota echipa oaspete invalida (minim 1.01)!"; txtCotaOaspete.Focus(); return false; }

            string dataText = txtDataMeci.Text.Trim();
            if (dataText == "dd/MM/yyyy HH:mm" || string.IsNullOrWhiteSpace(dataText))
            { eroare = "Introdu data meciului!"; txtDataMeci.Focus(); return false; }

            //documentatie claude.ai + microsoft datetime.tryparseexact
            //https://learn.microsoft.com/en-us/dotnet/api/system.datetime.tryparseexact

            if (!DateTime.TryParseExact(dataText, "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime data))
            { eroare = "Format data invalid! Foloseste: dd/MM/yyyy\nEx: 25/06/2025"; txtDataMeci.Focus(); return false; }

            if (data < DateTime.Now)
            { eroare = "Data meciului nu poate fi in trecut!"; txtDataMeci.Focus(); return false; }

            return true;
        }

        private bool ValideazaPariu(out string eroare)
        {
            eroare = "";

            if (string.IsNullOrWhiteSpace(txtNumeParior.Text))
            { eroare = "Introdu numele pariorului!"; txtNumeParior.Focus(); return false; }

            if (comboMeciPariu.SelectedItem == null)
            { eroare = "Selecteaza un meci!"; comboMeciPariu.Focus(); return false; }

            if (!double.TryParse(txtSumaPariata.Text, out double suma) || suma <= 0)
            { eroare = "Suma pariata invalida!"; txtSumaPariata.Focus(); return false; }

            if (suma < 2)
            { eroare = "Suma minima de pariere este 2 RON!"; txtSumaPariata.Focus(); return false; }

            if (suma > 10000)
            { eroare = "Suma maxima de pariere este 10.000 RON. Pariaza responsabil!"; txtSumaPariata.Focus(); return false; }

            return true;
        }

        private bool ValideazaUtilizator(out string eroare)
        {
            eroare = "";

            if (string.IsNullOrWhiteSpace(txtNumeUtil.Text))
            { eroare = "Introdu numele utilizatorului!"; txtNumeUtil.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtEmailUtil.Text) || !txtEmailUtil.Text.Contains("@"))
            { eroare = "Email invalid!"; txtEmailUtil.Focus(); return false; }

            bool emailExista = false;
            foreach (Utilizator u in utilizatori)
                if (u.Email.ToLower() == txtEmailUtil.Text.Trim().ToLower()) { emailExista = true; break; }
            if (emailExista)
            { eroare = "Exista deja un utilizator cu acest email!"; txtEmailUtil.Focus(); return false; }

            if (!double.TryParse(txtSoldUtil.Text, out double sold) || sold < 0)
            { eroare = "Soldul initial trebuie sa fie un numar pozitiv!"; txtSoldUtil.Focus(); return false; }

            return true;
        }

        private void btnAdaugaMeci_Click(object sender, EventArgs e)
        {
            if (!ValideazaMeci(out string err))
            {
                MessageBox.Show(err, "Validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime data = DateTime.ParseExact(txtDataMeci.Text.Trim(), "dd/MM/yyyy HH:mm",
                System.Globalization.CultureInfo.InvariantCulture);

            var meci = new Meci(
                nextMeciId++,
                txtEchipaAcasa.Text.Trim(),
                txtEchipaOaspete.Text.Trim(),
                (Sport)comboSport.SelectedItem,
                data,
                double.Parse(txtCotaAcasa.Text),
                double.Parse(txtCotaEgal.Text),
                double.Parse(txtCotaOaspete.Text)
            );

            meciuri.Add(meci);
            SalveazaToate();
            PopuleazaListaMeciuri();
            PopuleazaComboMeciPariu();
            CurataFormularMeci();
            statusLabel.Text = $"Meci adaugat: {meci}";
        }

        private void btnPlaseazaPariu_Click(object sender, EventArgs e)
        {
            if (!ValideazaPariu(out string err))
            {
                MessageBox.Show(err, "Validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var meci = (Meci)comboMeciPariu.SelectedItem;
            var tip = (TipPariu)comboTipPariu.SelectedItem;
            double suma = double.Parse(txtSumaPariata.Text);
            double cota = tip == TipPariu.EchipaAcasa ? meci.CotaEchipaAcasa
                        : tip == TipPariu.Egal ? meci.CotaEgal
                        : meci.CotaEchipaOaspete;

            var pariu = new Pariu(nextPariuId++, txtNumeParior.Text.Trim(), meci.Id, tip, suma, cota);
            pariuri.Add(pariu);
            SalveazaToate();
            PopuleazaListaPariuri();
            PopuleazaListaUtilizatori();
            CurataFormularPariu();

            MessageBox.Show(
                $"Pariu plasat cu succes!\n\n" +
                $"Parior: {pariu.NumeParior}\n" +
                $"Meci: {meci}\n" +
                $"Selectie: {tip}\n" +
                $"Suma: {suma:F2} RON x {cota:F2} = {pariu.CastigPotential:F2} RON castig potential\n\n" +
                "Pariaza responsabil! Interzis sub 18 ani!",
                "Pariu confirmat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAdaugaUtil_Click(object sender, EventArgs e)
        {
            if (!ValideazaUtilizator(out string err))
            {
                MessageBox.Show(err, "Validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var u = new Utilizator(nextUtilId++, txtNumeUtil.Text.Trim(), txtEmailUtil.Text.Trim(), double.Parse(txtSoldUtil.Text));
            utilizatori.Add(u);
            SalveazaToate();
            PopuleazaListaUtilizatori();

            txtNumeUtil.Clear();
            txtEmailUtil.Clear();
            txtSoldUtil.Text = "0";
            statusLabel.Text = $"Utilizator inregistrat: {u.Nume}";
        }

        private void CurataFormularMeci()
        {
            txtEchipaAcasa.Clear();
            txtEchipaOaspete.Clear();
            txtCotaAcasa.Clear();
            txtCotaEgal.Clear();
            txtCotaOaspete.Clear();
            txtDataMeci.Text = "dd/MM/yyyy HH:mm";
            txtDataMeci.ForeColor = Color.Gray;
            comboSport.SelectedIndex = 0;
        }

        private void CurataFormularPariu()
        {
            txtNumeParior.Clear();  
            txtSumaPariata.Clear();
            comboTipPariu.SelectedIndex = 0;
            lblCastigPotential.Text = "Castig potential: -";
        }

        private void meniuNouMeci_Click(object sender, EventArgs e) { tabControl.SelectedTab = tabMeciuri; txtEchipaAcasa.Focus(); }
        private void meniuNouPariu_Click(object sender, EventArgs e) { tabControl.SelectedTab = tabPariuri; txtNumeParior.Focus(); }
        private void meniuVizualizareMeciuri_Click(object sender, EventArgs e) { tabControl.SelectedTab = tabMeciuri; PopuleazaListaMeciuri(); }
        private void meniuVizualizarePariuri_Click(object sender, EventArgs e) { tabControl.SelectedTab = tabPariuri; PopuleazaListaPariuri(); }

        private void meniuSalveaza_Click(object sender, EventArgs e)
        {
            SalveazaToate();
            MessageBox.Show("Date salvate cu succes!", "DICEBet🎲", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void meniuIncarcare_Click(object sender, EventArgs e)
        {
            IncarcaDate();
            PopuleazaListaMeciuri();
            PopuleazaListaPariuri();
            PopuleazaListaUtilizatori();
            PopuleazaComboMeciPariu();
            MessageBox.Show("Date reincarcate din baza de date!", "DICEBet🎲", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void meniuIesire_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Esti sigur ca vrei sa inchizi DICEBet🎲?\nNorocul te asteapta data viitoare!",
                "Iesire", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes) { SalveazaToate(); Application.Exit(); }
        }

        private void meniuClasament_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3(connString);
            f3.Show();
        }

        private void meniuDespre_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "DICEBet🎲 v1.0\n\n" +
                "Aplicatie de gestionare pariuri sportive\n" +
                "Sporturi: Fotbal, Baschet, Tenis\n\n" +
                "DICE🎲 = Departamentul de Informatică şi Cibernetică Economică\n\n" +
                "Interzis persoanelor sub 18 ani!\n" +
                "Jocul de noroc poate crea dependenta.\n\n" +
                "\"Norocul favorizeaza mintile pregatite.\"\n- Nu neaparat la pariuri, dar suna bine",
                "Despre DICEBet🎲", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                SalveazaToate();
                statusLabel.Text = "Date salvate cu Ctrl+S";
            }
            else if (e.Control && e.KeyCode == Keys.R)
            {
                IncarcaDate();
                PopuleazaListaMeciuri();
                PopuleazaListaPariuri();
                PopuleazaListaUtilizatori();
                PopuleazaComboMeciPariu();
                statusLabel.Text = "Date restaurate cu Ctrl+R";
            }
            else if (e.Control && e.KeyCode == Keys.M)
            {
                tabControl.SelectedTab = tabMeciuri;
            }
            else if (e.Control && e.KeyCode == Keys.P)
            {
                tabControl.SelectedTab = tabPariuri;
            }
            else if (e.Control && e.KeyCode == Keys.U)
            {
                tabControl.SelectedTab = tabUtilizatori;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                if (tabControl.SelectedTab == tabMeciuri) CurataFormularMeci();
                else if (tabControl.SelectedTab == tabPariuri) CurataFormularPariu();
            }
            else if (e.Control && e.KeyCode == Keys.T)
            {
                tabControl.SelectedTab = tabStatistici;
            }
        }

        private void contextMenuMeciuri_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool sel = listViewMeciuri.SelectedItems.Count > 0;
            contextStergereMeci.Enabled = sel;
            contextToggleActiv.Enabled = sel;
        }

        private void contextStergereMeci_Click(object sender, EventArgs e)
        {
            if (listViewMeciuri.SelectedItems.Count == 0) return;
            var meci = (Meci)listViewMeciuri.SelectedItems[0].Tag;
            if (MessageBox.Show($"Stergi meciul: {meci}?", "Confirmare",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                meciuri.Remove(meci);
                PopuleazaListaMeciuri();
                PopuleazaComboMeciPariu();
                SalveazaToate();
            }
        }

        private void contextToggleActiv_Click(object sender, EventArgs e)
        {
            if (listViewMeciuri.SelectedItems.Count == 0) return;
            var meci = (Meci)listViewMeciuri.SelectedItems[0].Tag;
            meci.EsteActiv = !meci.EsteActiv;
            SalveazaToate();
            PopuleazaListaMeciuri();
            PopuleazaComboMeciPariu();
            statusLabel.Text = $"Meci #{meci.Id} marcat ca {(meci.EsteActiv ? "Activ" : "Inchis")}";
        }

        private void contextMenuPariuri_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool sel = listViewPariuri.SelectedItems.Count > 0;
            contextMarcheazaCastigat.Enabled = sel;
            contextMarcheazaPierdut.Enabled = sel;
            contextStergerePariu.Enabled = sel;
        }

        private void contextMarcheazaCastigat_Click(object sender, EventArgs e)
        {
            if (listViewPariuri.SelectedItems.Count == 0) return;
            var pariu = (Pariu)listViewPariuri.SelectedItems[0].Tag;
            pariu.Status = StatusPariu.Castigat;
            SalveazaToate();
            PopuleazaListaPariuri();
            PopuleazaListaUtilizatori();
            statusLabel.Text = $"Pariu #{pariu.Id} castigat! {pariu.CastigPotential:F2} RON";
        }

        private void contextMarcheazaPierdut_Click(object sender, EventArgs e)
        {
            if (listViewPariuri.SelectedItems.Count == 0) return;
            var pariu = (Pariu)listViewPariuri.SelectedItems[0].Tag;
            pariu.Status = StatusPariu.Pierdut;
            SalveazaToate();
            PopuleazaListaPariuri();
            PopuleazaListaUtilizatori();
            statusLabel.Text = $"Pariu #{pariu.Id} pierdut. Data viitoare, poate!";
        }

        private void contextStergerePariu_Click(object sender, EventArgs e)
        {
            if (listViewPariuri.SelectedItems.Count == 0) return;
            var pariu = (Pariu)listViewPariuri.SelectedItems[0].Tag;
            if (MessageBox.Show($"Stergi pariul #{pariu.Id}?", "Confirmare",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                pariuri.Remove(pariu);
                PopuleazaListaPariuri();
                SalveazaToate();
            }
        }

        private void contextMenuUtil_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            contextStergereUtil.Enabled = listViewUtilizatori.SelectedItems.Count > 0;
        }

        private void contextStergereUtil_Click(object sender, EventArgs e)
        {
            if (listViewUtilizatori.SelectedItems.Count == 0) return;
            var u = (Utilizator)listViewUtilizatori.SelectedItems[0].Tag;
            if (MessageBox.Show($"Stergi utilizatorul {u.Nume}?", "Confirmare",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                utilizatori.Remove(u);
                PopuleazaListaUtilizatori();
                SalveazaToate();
            }
        }

        // calcul live al castigului potential la fiecare modificare a sumei
        private void txtSumaPariata_TextChanged(object sender, EventArgs e)
        {
            if (comboMeciPariu.SelectedItem == null) { lblCastigPotential.Text = "Castig potential: -"; return; }
            if (!double.TryParse(txtSumaPariata.Text, out double suma)) { lblCastigPotential.Text = "Castig potential: -"; return; }

            var meci = (Meci)comboMeciPariu.SelectedItem;
            var tip = (TipPariu)comboTipPariu.SelectedItem;
            double cota = tip == TipPariu.EchipaAcasa ? meci.CotaEchipaAcasa
                        : tip == TipPariu.Egal ? meci.CotaEgal
                        : meci.CotaEchipaOaspete;

            lblCastigPotential.Text = $"Castig potential: {Math.Round(suma * cota, 2):F2} RON (cota {cota:F2})";
        }

        private void comboMeciPariu_SelectedIndexChanged(object sender, EventArgs e) => txtSumaPariata_TextChanged(sender, e);
        private void comboTipPariu_SelectedIndexChanged(object sender, EventArgs e) => txtSumaPariata_TextChanged(sender, e);
        private void Form1_FormClosing(object sender, FormClosingEventArgs e) => SalveazaToate();
        private void btnVerificaBilet_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2(pariuri, meciuri);
            frm.ShowDialog();
        }

        // Grafic despre situatia biletelor
        private void panelGrafic_Paint(object sender, PaintEventArgs e)
        {
            Graphics gr = e.Graphics;

            string[] etichete = { "InAsteptare", "Castigat", "Pierdut" };
            int[] valori = new int[3];

            foreach (Pariu p in pariuri)
            {
                if (p.Status == StatusPariu.InAsteptare) valori[0]++;
                else if (p.Status == StatusPariu.Castigat) valori[1]++;
                else if (p.Status == StatusPariu.Pierdut) valori[2]++;
            }

            const int marg = 10;
            Rectangle rec = new Rectangle(
                panelGrafic.ClientRectangle.X + marg,
                panelGrafic.ClientRectangle.Y + 2 * marg,
                panelGrafic.ClientRectangle.Width - 2 * marg,
                panelGrafic.ClientRectangle.Height - 6 * marg);

            Pen pen = new Pen(Color.Red, 3);
            gr.DrawRectangle(pen, rec);

            int nrElem = valori.Length;
            int vMax = 1;
            foreach (int v in valori)
                if (v > vMax) vMax = v;

            double latime = (double)rec.Width / nrElem / 4;
            double distanta = (rec.Width - nrElem * latime) / (nrElem + 1);

            Brush br = new SolidBrush(Color.FromArgb(30, 100, 200));
            Font font = new Font(FontFamily.GenericMonospace, 12);

            Rectangle[] recs = new Rectangle[nrElem];
            for (int i = 0; i < nrElem; i++)
            {
                recs[i] = new Rectangle(
                    (int)(rec.Location.X + (i + 1) * distanta + i * latime),
                    (int)(rec.Location.Y + rec.Height - (double)valori[i] / vMax * rec.Height),
                    (int)latime,
                    (int)((double)valori[i] / vMax * rec.Height));
                gr.DrawString(valori[i].ToString(), font, br,
                    new Point((int)(recs[i].Location.X + latime / 2), recs[i].Location.Y - font.Height));
                gr.DrawString(etichete[i], font, new SolidBrush(Color.Black),
                    new Point(recs[i].Location.X, rec.Location.Y + rec.Height + 8));
            }
            gr.FillRectangles(br, recs);
        }

        private void btnActualizeazaGrafic_Click(object sender, EventArgs e)
        {
            panelGrafic.Invalidate();
        }

        // Print (printeaza bilet)
        private void pd_print(object sender, PrintPageEventArgs e)
        {
            Graphics gr = e.Graphics;
            Font fontTitlu = new Font(FontFamily.GenericSansSerif, 16);
            Font fontNormal = new Font(FontFamily.GenericSansSerif, 12);
            Brush br = new SolidBrush(Color.Black);

            Pariu pariu = (Pariu)listViewPariuri.SelectedItems[0].Tag;
            Meci meci = null;
            foreach (Meci m in meciuri)
                if (m.Id == pariu.MeciId) { meci = m; break; }

            int x = 40;
            int y = 40;

            gr.DrawString("DICEBet - Bilet Pariu", fontTitlu, br, x, y); y += 40;
            gr.DrawString("------------------------------", fontNormal, br, x, y); y += 25;
            gr.DrawString("Pariu #" + pariu.Id, fontNormal, br, x, y); y += 25;
            gr.DrawString("Parior: " + pariu.NumeParior, fontNormal, br, x, y); y += 25;
            gr.DrawString("Meci: " + (meci != null ? meci.ToString() : "Meci #" + pariu.MeciId), fontNormal, br, x, y); y += 25;
            gr.DrawString("Selectie: " + pariu.TipPariu, fontNormal, br, x, y); y += 25;
            gr.DrawString("Suma pariata: " + pariu.SumaPariata.ToString("F2") + " RON", fontNormal, br, x, y); y += 25;
            gr.DrawString("Cota: " + pariu.CotaAleasа.ToString("F2"), fontNormal, br, x, y); y += 25;
            gr.DrawString("Castig potential: " + pariu.CastigPotential.ToString("F2") + " RON", fontNormal, br, x, y); y += 25;
            gr.DrawString("Status: " + pariu.Status, fontNormal, br, x, y); y += 25;
            gr.DrawString("Data plasare: " + pariu.DataPlasare.ToString("dd/MM/yyyy HH:mm"), fontNormal, br, x, y); y += 40;
            gr.DrawString("------------------------------", fontNormal, br, x, y); y += 25;
            gr.DrawString("Interzis persoanelor sub 18 ani!", fontNormal, new SolidBrush(Color.Red), x, y);
        }

        private void btnPrinteazaBilet_Click(object sender, EventArgs e)
        {
            if (listViewPariuri.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecteaza un pariu din lista!", "Printare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(pd_print);
            PrintPreviewDialog dlg = new PrintPreviewDialog();
            dlg.Document = pd;
            dlg.ShowDialog();
        }

        // Drag & Drop
        private void listViewMeciuri_MouseDown(object sender, MouseEventArgs e)
        {
            if (listViewMeciuri.SelectedItems.Count == 0) return;
            Meci meci = (Meci)listViewMeciuri.SelectedItems[0].Tag;
            listViewMeciuri.DoDragDrop(meci, DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void listBoxFavorite_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.None;
            if ((e.KeyState & 8) == 8 && (e.AllowedEffect & DragDropEffects.Copy) == DragDropEffects.Copy)
                e.Effect = DragDropEffects.Copy;
            else
                if ((e.AllowedEffect & DragDropEffects.Move) == DragDropEffects.Move)
                e.Effect = DragDropEffects.Move;
        }

        private void listBoxFavorite_DragDrop(object sender, DragEventArgs e)
        {
            Meci meci = (Meci)e.Data.GetData(typeof(Meci));
            if (meci == null) return;
            foreach (object item in listBoxFavorite.Items)
                if (item.ToString() == meci.ToString()) return;
            listBoxFavorite.Items.Add(meci.EchipaAcasa + " vs " + meci.EchipaOaspete);
            statusLabel.Text = "Meci adaugat la favorite: " + meci.ToString();
        }

        private void listBoxFavorite_MouseDown(object sender, MouseEventArgs e)
        {
            if (listBoxFavorite.Items.Count == 0) return;
            if (listBoxFavorite.SelectedItem == null) return;
            listBoxFavorite.DoDragDrop(listBoxFavorite.SelectedItem, DragDropEffects.Move);
        }

        private void listViewMeciuri_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.None;
            if ((e.KeyState & 8) == 8 && (e.AllowedEffect & DragDropEffects.Copy) == DragDropEffects.Copy)
                e.Effect = DragDropEffects.Copy;
            else
                if ((e.AllowedEffect & DragDropEffects.Move) == DragDropEffects.Move)
                e.Effect = DragDropEffects.Move;
        }

        private void listViewMeciuri_DragDrop(object sender, DragEventArgs e)
        {
            string text = e.Data.GetData(typeof(string)) as string; 
            if (text == null) return;
            listBoxFavorite.Items.Remove(text);
            if (listBoxFavorite.Items.Count == 0)
                listBoxFavorite.Items.Add("-- Trage meciuri aici --");
            statusLabel.Text = "Meci eliminat din favorite.";
        }

        private void txtData_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9'
                || e.KeyChar == (char)8
                || e.KeyChar == '/'
                || e.KeyChar == ' ')
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void txtCota_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9'
                || e.KeyChar == (char)8
                || e.KeyChar == '.')
                e.Handled = false;
            else
                e.Handled = true;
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
