using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace DICEBet
{
    public partial class Form3 : Form
    {
        string connString;

        public Form3(string connString)
        {
            InitializeComponent();
            this.connString = connString;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            OleDbConnection conexiune = new OleDbConnection(connString);
            OleDbDataAdapter adaptor = new OleDbDataAdapter("SELECT * FROM pariuri", conexiune);
            DataSet ds = new DataSet();
            adaptor.Fill(ds, "pariuri");
            DataTable tabelaPariuri = ds.Tables["pariuri"];
            DataTable tabelaCastigat = new DataTable();
            tabelaCastigat.Columns.Add("Parior");
            tabelaCastigat.Columns.Add("Total Castigat (RON)");

            DataTable tabelaPariat = new DataTable();
            tabelaPariat.Columns.Add("Parior");
            tabelaPariat.Columns.Add("Total Pariat (RON)");

            foreach (DataRow linie in tabelaPariuri.Rows)
            {
                string nume = linie["numeParior"].ToString();
                double suma = Convert.ToDouble(linie["sumaPariata"]);
                double cota = Convert.ToDouble(linie["cotaAleasa"]);
                string status = linie["status"].ToString();

                DataRow[] existaPariat = tabelaPariat.Select("Parior='" + nume + "'");
                if (existaPariat.Length == 0)
                    tabelaPariat.Rows.Add(nume, suma.ToString("F2"));
                else
                    existaPariat[0]["Total Pariat (RON)"] =
                        (Convert.ToDouble(existaPariat[0]["Total Pariat (RON)"]) + suma).ToString("F2");

                if (status == "Castigat")
                {
                    double castig = suma * cota;
                    DataRow[] existaCastigat = tabelaCastigat.Select("Parior='" + nume + "'");
                    if (existaCastigat.Length == 0)
                        tabelaCastigat.Rows.Add(nume, castig.ToString("F2"));
                    else
                        existaCastigat[0]["Total Castigat (RON)"] =
                            (Convert.ToDouble(existaCastigat[0]["Total Castigat (RON)"]) + castig).ToString("F2");
                }
            }

            clasamentUC1.Tabela = tabelaCastigat;
            clasamentUC2.Tabela = tabelaPariat;
        }
    }
}