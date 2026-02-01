using System;
using System.Collections.Generic;

namespace Ngadjou
{
    public static class GestionDistance
    {
        public static Dictionary<string, Dictionary<string, double>> GrapheVilles = new Dictionary<string, Dictionary<string, double>>();

        public static void InitialiserVilles()
        {
            GrapheVilles.Clear();
            GrapheVilles.Add("Paris", new Dictionary<string, double> { { "Lille", 220 }, { "Lyon", 460 }, { "Nantes", 380 }, { "Bordeaux", 580 } });
            GrapheVilles.Add("Lille", new Dictionary<string, double> { { "Paris", 220 }, { "Strasbourg", 520 } });
            GrapheVilles.Add("Strasbourg", new Dictionary<string, double> { { "Lille", 520 }, { "Lyon", 490 } });
            GrapheVilles.Add("Lyon", new Dictionary<string, double> { { "Paris", 460 }, { "Strasbourg", 490 }, { "Marseille", 315 }, { "Toulouse", 540 } });
            GrapheVilles.Add("Marseille", new Dictionary<string, double> { { "Lyon", 315 }, { "Nice", 200 }, { "Toulouse", 400 } });
            GrapheVilles.Add("Nice", new Dictionary<string, double> { { "Marseille", 200 } });
            GrapheVilles.Add("Toulouse", new Dictionary<string, double> { { "Marseille", 400 }, { "Lyon", 540 }, { "Bordeaux", 245 } });
            GrapheVilles.Add("Bordeaux", new Dictionary<string, double> { { "Paris", 580 }, { "Toulouse", 245 }, { "Nantes", 350 } });
            GrapheVilles.Add("Nantes", new Dictionary<string, double> { { "Paris", 380 }, { "Bordeaux", 350 }, { "Rennes", 110 } });
            GrapheVilles.Add("Rennes", new Dictionary<string, double> { { "Nantes", 110 }, { "Paris", 350 } });
        }

        public static (double distance, List<string>? chemin) CalculerDijkstra(string depart, string arrivee)
        {
            if (!GrapheVilles.ContainsKey(depart) || !GrapheVilles.ContainsKey(arrivee))
            return (0, null);

            var distances = new Dictionary<string, double>();
            var precedents = new Dictionary<string, string>();
            var noeudsNonVisites = new List<string>();

            foreach (var ville in GrapheVilles.Keys)
            {
                distances[ville] = double.MaxValue;
                noeudsNonVisites.Add(ville);
            }
            distances[depart] = 0;

            while (noeudsNonVisites.Count > 0)
            {
                noeudsNonVisites.Sort((x, y) => distances[x].CompareTo(distances[y]));
                string u = noeudsNonVisites[0];
                noeudsNonVisites.RemoveAt(0);

                if (u == arrivee) break;
                if (distances[u] == double.MaxValue) break;

                foreach (var voisin in GrapheVilles[u])
                {
                    double alt = distances[u] + voisin.Value;
                    if (alt < distances[voisin.Key])
                    {
                        distances[voisin.Key] = alt;
                        precedents[voisin.Key] = u;
                    }
                }
            }

            var chemin = new List<string>();
            string curr = arrivee;
            if (precedents.ContainsKey(arrivee) || arrivee == depart)
            {
                while (curr != null)
                {
                    chemin.Insert(0, curr);
                    precedents.TryGetValue(curr, out curr);
                }
            }

            return (distances[arrivee], chemin);
        }
    }
}
