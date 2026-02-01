using System.Collections.Generic;

namespace Ngadjou
{
    public class Commande
    {
        public required string Numero { get; set; }
        public required Client Client { get; set; }
        public required string VilleDepart { get; set; }
        public required string VilleArrivee { get; set; }
        public double DistanceKm { get; set; }
        public decimal Prix { get; set; }
        public required Salarie Chauffeur { get; set; }
        public required List<string> PlanDeRoute { get; set; }

        public override string ToString()
        {
            return $"CMD[{Numero}] {Client.Nom} : {VilleDepart}->{VilleArrivee} ({DistanceKm}km) - {Prix:F2}€";
        }
    }
}
