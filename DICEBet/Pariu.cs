using System;

namespace DICEBet
{
    public enum TipPariu { EchipaAcasa, Egal, EchipaOaspete }

    public enum StatusPariu { InAsteptare, Castigat, Pierdut }

    public class Pariu
    {
        private int id;
        private string numeParior;
        private int meciId;
        private TipPariu tipPariu;
        private double sumaPariata;
        private double cotaAleasa;
        private StatusPariu status;
        private DateTime dataPlasare;

        public int Id { get => id; set => id = value; }
        public string NumeParior { get => numeParior; set => numeParior = value; }
        public int MeciId { get => meciId; set => meciId = value; }
        public TipPariu TipPariu { get => tipPariu; set => tipPariu = value; }
        public double SumaPariata { get => sumaPariata; set => sumaPariata = value; }
        public double CotaAleasа { get => cotaAleasa; set => cotaAleasa = value; }
        public double CastigPotential { get { return Math.Round(sumaPariata * cotaAleasa, 2); } }
        public StatusPariu Status { get => status; set => status = value; }
        public DateTime DataPlasare { get => dataPlasare; set => dataPlasare = value; }

        public Pariu() { status = StatusPariu.InAsteptare; dataPlasare = DateTime.Now; }

        public Pariu(int id, string nume, int meciId, TipPariu tip, double suma, double cota)
        {
            this.id = id;
            this.numeParior = nume;
            this.meciId = meciId;
            this.tipPariu = tip;
            this.sumaPariata = suma;
            this.cotaAleasa = cota;
            this.status = StatusPariu.InAsteptare;
            this.dataPlasare = DateTime.Today;
        }

        public override string ToString()
        {
            return "#" + id + " | " + numeParior + " | Meci #" + meciId + " | " +
                   tipPariu + " | " + sumaPariata + " RON x " + cotaAleasa +
                   " = " + CastigPotential + " RON | " + status;
        }

        // format cu separator |, conversie cu Parse (sursa: documentatie Claude.ai)
        public string Serialize()
        {
            return id + "|" + numeParior + "|" + meciId + "|" + tipPariu + "|" +
                   sumaPariata + "|" + cotaAleasa + "|" + status + "|" + dataPlasare.ToString("O");
        }

        public static Pariu Deserialize(string linie)
        {
            string[] p = linie.Split('|');
            Pariu par = new Pariu();
            par.id = int.Parse(p[0]);
            par.numeParior = p[1];
            par.meciId = int.Parse(p[2]);
            par.tipPariu = (TipPariu)Enum.Parse(typeof(TipPariu), p[3]);
            par.sumaPariata = double.Parse(p[4]);
            par.cotaAleasa = double.Parse(p[5]);
            par.status = (StatusPariu)Enum.Parse(typeof(StatusPariu), p[6]);
            par.dataPlasare = DateTime.Parse(p[7]);
            return par;
        }
    }
}