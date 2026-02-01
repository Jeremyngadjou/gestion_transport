using System;

namespace Ngadjou
{
    public class Salarie
    {
        public string Nom { get; set; } = string.Empty;
        public string Poste { get; set; } = string.Empty;
        public int Anciennete { get; set; }
        public double TauxHoraireBase { get; set; }

        public double CalculerTauxHoraire()
        {
            return TauxHoraireBase * (1 + (Anciennete * 0.05));
        }

        public override string ToString()
        {
            return $"{Poste}: {Nom} (Anc: {Anciennete} ans)";
        }
    }
}
