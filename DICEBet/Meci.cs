using System;

namespace DICEBet
{
    public enum Sport { Fotbal, Baschet, Tenis }

    public class Meci
    {
        private int id;
        private string echipaAcasa;
        private string echipaOaspete;
        private Sport sport;
        private DateTime dataMeci;
        private double cotaEchipaAcasa;
        private double cotaEgal;
        private double cotaEchipaOaspete;
        private bool esteActiv;

        public int Id { get => id; set => id = value; }
        public string EchipaAcasa { get => echipaAcasa; set => echipaAcasa = value; }
        public string EchipaOaspete { get => echipaOaspete; set => echipaOaspete = value; }
        public Sport Sport { get => sport; set => sport = value; }
        public DateTime DataMeci { get => dataMeci; set => dataMeci = value; }
        public double CotaEchipaAcasa { get => cotaEchipaAcasa; set => cotaEchipaAcasa = value; }
        public double CotaEgal { get => cotaEgal; set => cotaEgal = value; }
        public double CotaEchipaOaspete { get => cotaEchipaOaspete; set => cotaEchipaOaspete = value; }
        public bool EsteActiv { get => esteActiv; set => esteActiv = value; }

        public Meci() { esteActiv = true; }

        public Meci(int id, string acasa, string oaspete, Sport sport, DateTime data,
                    double cotaA, double cotaE, double cotaO)
        {
            this.id = id;
            this.echipaAcasa = acasa;
            this.echipaOaspete = oaspete;
            this.sport = sport;
            this.dataMeci = data;
            this.cotaEchipaAcasa = cotaA;
            this.cotaEgal = cotaE;
            this.cotaEchipaOaspete = cotaO;
            this.esteActiv = true;
        }

        public override string ToString()
        {
            return echipaAcasa + " vs " + echipaOaspete + " | " + sport + " | " + dataMeci.ToString("dd/MM/yyyy");
        }

        // format cu separator |, conversie cu Parse (sursa: documentatie Claude.ai)
        public string Serialize()
        {
            return id + "|" + echipaAcasa + "|" + echipaOaspete + "|" + sport + "|" +
                   dataMeci.ToString("O") + "|" + cotaEchipaAcasa + "|" + cotaEgal + "|" +
                   cotaEchipaOaspete + "|" + esteActiv;
        }

        public static Meci Deserialize(string linie)
        {
            string[] p = linie.Split('|');
            Meci m = new Meci();
            m.id = int.Parse(p[0]);
            m.echipaAcasa = p[1];
            m.echipaOaspete = p[2];
            m.sport = (Sport)Enum.Parse(typeof(Sport), p[3]);
            m.dataMeci = DateTime.Parse(p[4]);
            m.cotaEchipaAcasa = double.Parse(p[5]);
            m.cotaEgal = double.Parse(p[6]);
            m.cotaEchipaOaspete = double.Parse(p[7]);
            m.esteActiv = bool.Parse(p[8]);
            return m;
        }
    }
}