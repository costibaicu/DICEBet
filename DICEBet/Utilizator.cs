using System;
using System.Collections.Generic;

namespace DICEBet
{
    public class Utilizator
    {
        private int id;
        private string nume;
        private string email;
        private double sold;
        private DateTime dataInregistrare;
        private bool esteActiv;

        public int Id { get => id; set => id = value; }
        public string Nume { get => nume; set => nume = value; }
        public string Email { get => email; set => email = value; }
        public double Sold { get => sold; set => sold = value; }
        public DateTime DataInregistrare { get => dataInregistrare; set => dataInregistrare = value; }
        public bool EsteActiv { get => esteActiv; set => esteActiv = value; }

        public Utilizator() { dataInregistrare = DateTime.Now; esteActiv = true; }

        public Utilizator(int id, string nume, string email, double sold)
        {
            this.id = id;
            this.nume = nume;
            this.email = email;
            this.sold = sold;
            this.dataInregistrare = DateTime.Now;
            this.esteActiv = true;
        }

        public int NrPariuri(List<Pariu> toatePariurile)
        {
            int count = 0;
            foreach (Pariu p in toatePariurile)
                if (p.NumeParior == nume) count++;
            return count;
        }

        public double TotalPariatRON(List<Pariu> toatePariurile)
        {
            double total = 0;
            foreach (Pariu p in toatePariurile)
                if (p.NumeParior == nume) total += p.SumaPariata;
            return total;
        }

        public double TotalCastigat(List<Pariu> toatePariurile)
        {
            double total = 0;
            foreach (Pariu p in toatePariurile)
                if (p.NumeParior == nume && p.Status == StatusPariu.Castigat)
                    total += p.CastigPotential;
            return total;
        }

        public double TotalPierdut(List<Pariu> toatePariurile)
        {
            double total = 0;
            foreach (Pariu p in toatePariurile)
                if (p.NumeParior == nume && p.Status == StatusPariu.Pierdut)
                    total += p.SumaPariata;
            return total;
        }

        public override string ToString()
        {
            return nume + " (" + email + ") - sold: " + sold.ToString("F2") + " RON";
        }

        // format cu separator |, conversie cu Parse (sursa: documentatie Claude.ai)
        public string Serialize()
        {
            return id + "|" + nume + "|" + email + "|" + sold + "|" +
                   dataInregistrare.ToString("O") + "|" + esteActiv;
        }

        public static Utilizator Deserialize(string linie)
        {
            string[] p = linie.Split('|');
            Utilizator u = new Utilizator();
            u.id = int.Parse(p[0]);
            u.nume = p[1];
            u.email = p[2];
            u.sold = double.Parse(p[3]);
            u.dataInregistrare = DateTime.Parse(p[4]);
            u.esteActiv = bool.Parse(p[5]);
            return u;
        }
    }
}