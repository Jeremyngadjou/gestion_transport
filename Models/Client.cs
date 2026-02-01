using System.Collections.Generic;

namespace Ngadjou
{
    public class Client
    {
        public string Nom { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;
        public decimal MontantAchatsCumule { get; set; } = 0;
        public List<Commande> Commandes { get; set; } = new List<Commande>();

        public override string ToString()
        {
            return $"Client: {Nom} | Ville: {Ville} | Achats: {MontantAchatsCumule}€";
        }
    }
}
