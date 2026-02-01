using System;
using System.Collections.Generic;
using System.Linq;

namespace Ngadjou
{
    // Programme principal réduit : logique d'interface et initialisation
    class Program
    {
        static List<Client> listeClients = new List<Client>();
        static Noeud<Salarie> organigramme; // Racine de l'arbre
        static List<Commande> historiqueCommandes = new List<Commande>();

        static void Main(string[] args)
        {
            GestionDistance.InitialiserVilles();
            InitialiserDonnees();

            bool continuer = true;
            while (continuer)
            {
                Console.Clear();
                Console.WriteLine("APPLICATION TRANSPORT - NGADJOU ");
                Console.WriteLine("1. Module CLIENTS");
                Console.WriteLine("2. Module SALARIES (Organigramme)");
                Console.WriteLine("3. Module COMMANDES");
                Console.WriteLine("4. Quitter");
                Console.Write("Votre choix : ");

                switch (Console.ReadLine())
                {
                    case "1": MenuClients(); break;
                    case "2": MenuSalarie(); break;
                    case "3": MenuCommande(); break;
                    case "4": continuer = false; break;
                }
            }
        }

        static void MenuClients()
        {
            Console.Clear();
            Console.WriteLine("--- GESTION CLIENTS ---");
            Console.WriteLine("1. Ajouter un client");
            Console.WriteLine("2. Afficher par Ordre Alphabétique");
            Console.WriteLine("3. Afficher par Ville");
            Console.WriteLine("4. Afficher par Montant Achats (Meilleurs clients)");
            Console.Write("Choix : ");

            string choix = Console.ReadLine();
            if (choix == "1")
            {
                Console.Write("Nom : "); string nom = Console.ReadLine();
                Console.Write("Ville : "); string ville = Console.ReadLine();
                listeClients.Add(new Client { Nom = nom, Ville = ville });
            }
            else if (choix == "2")
            {
                var tries = listeClients.OrderBy(c => c.Nom).ToList();
                tries.ForEach(c => Console.WriteLine(c));
            }
            else if (choix == "3")
            {
                var tries = listeClients.OrderBy(c => c.Ville).ToList();
                tries.ForEach(c => Console.WriteLine(c));
            }
            else if (choix == "4")
            {
                var tries = listeClients.OrderByDescending(c => c.MontantAchatsCumule).ToList();
                tries.ForEach(c => Console.WriteLine(c));
            }
            Console.WriteLine("Appuyez sur Entrée pour revenir...");
            Console.ReadLine();
        }

        static void MenuSalarie()
        {
            Console.Clear();
            Console.WriteLine("--- GESTION SALARIÉS (ARBRE N-AIRE) ---");
            Console.WriteLine("1. Afficher l'organigramme");
            Console.WriteLine("2. Embaucher un salarié (Ajouter au nœud)");
            Console.WriteLine("3. Licencier un salarié (Supprimer du nœud)");
            Console.Write("Choix : ");

            string choix = Console.ReadLine();
            if (choix == "1")
            {
                organigramme.Afficher();
            }
            else if (choix == "2")
            {
                Console.Write("Nom du chef : "); string chefNom = Console.ReadLine();
                var noeudChef = organigramme.Rechercher(s => s.Nom.Equals(chefNom, StringComparison.OrdinalIgnoreCase));

                if (noeudChef != null)
                {
                    Console.Write("Nom du nouveau : "); string nom = Console.ReadLine();
                    Console.Write("Poste : "); string poste = Console.ReadLine();
                    Console.Write("Ancienneté (années) : "); int anc = int.Parse(Console.ReadLine());

                    Salarie nouveau = new Salarie { Nom = nom, Poste = poste, Anciennete = anc, TauxHoraireBase = 20 };
                    noeudChef.Enfants.Add(new Noeud<Salarie>(nouveau));
                    Console.WriteLine("Salarié ajouté !");
                }
                else Console.WriteLine("Chef introuvable.");
            }
            else if (choix == "3")
            {
                Console.WriteLine("\n--- LICENCIEMENT (Conservation de l'équipe) ---");
                Console.Write("Nom du salarié à licencier : ");
                string nomSalarie = Console.ReadLine();

                if (organigramme.Valeur.Nom.Equals(nomSalarie, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Impossible de licencier le PDG (Racine) !");
                }
                else
                {
                    bool resultat = organigramme.LicencierSalarie(s => s.Nom.Equals(nomSalarie, StringComparison.OrdinalIgnoreCase));

                    if (resultat)
                    {
                        Console.WriteLine($"Le manager '{nomSalarie}' est parti. Son équipe a été rattachée à son chef.");
                        organigramme.Afficher();
                    }
                    else
                    {
                        Console.WriteLine($"Erreur : Le salarié '{nomSalarie}' est introuvable.");
                    }
                }
            }
            Console.WriteLine("Appuyez sur Entrée...");
            Console.ReadLine();
        }

        static void MenuCommande()
        {
            Console.Clear();
            Console.WriteLine("--- GESTION COMMANDES ---");
            Console.WriteLine("1. Créer une nouvelle commande");
            Console.WriteLine("2. Afficher historique");

            if (Console.ReadLine() == "1")
            {
                Console.WriteLine("Choisir client (index):");
                for (int i = 0; i < listeClients.Count; i++) Console.WriteLine($"{i}. {listeClients[i].Nom}");
                int idxC = int.Parse(Console.ReadLine());
                Client client = listeClients[idxC];

                Console.WriteLine("Villes dispos: " + string.Join(", ", GestionDistance.GrapheVilles.Keys));
                Console.Write("Départ : "); string departInput = Console.ReadLine() ?? string.Empty;
                var depart = GestionDistance.GrapheVilles.Keys.FirstOrDefault(k => k.Equals(departInput, StringComparison.OrdinalIgnoreCase));
                if (depart == null)
                {
                    Console.WriteLine("Ville de départ introuvable !");
                    return;
                }

                Console.Write("Arrivée : "); string arriveeInput = Console.ReadLine() ?? string.Empty;
                var arrivee = GestionDistance.GrapheVilles.Keys.FirstOrDefault(k => k.Equals(arriveeInput, StringComparison.OrdinalIgnoreCase));
                if (arrivee == null)
                {
                    Console.WriteLine("Ville d'arrivée introuvable !");
                    return;
                }

                var resultat = GestionDistance.CalculerDijkstra(depart, arrivee);
                if (resultat.chemin == null) { Console.WriteLine("Chemin impossible !"); return; }

                Console.WriteLine($"Distance: {resultat.distance} km");
                Console.WriteLine("Plan de route: " + string.Join(" -> ", resultat.chemin));

                Console.WriteLine("Sélection automatique du chauffeur...");
                Salarie chauffeur = new Salarie { Nom = "Martin", Poste = "Chauffeur", Anciennete = 5, TauxHoraireBase = 15 };
                double taux = chauffeur.CalculerTauxHoraire();

                decimal prix = (decimal)(resultat.distance * 0.5 + taux * (resultat.distance / 80));
                Console.WriteLine($"Prix estimé: {prix:F2} €");

                Console.Write("Valider ? (o/n) ");
                if (Console.ReadLine() == "o")
                {
                    Commande cmd = new Commande
                    {
                        Numero = Guid.NewGuid().ToString().Substring(0, 6),
                        Client = client,
                        VilleDepart = depart,
                        VilleArrivee = arrivee,
                        DistanceKm = resultat.distance,
                        Prix = prix,
                        Chauffeur = chauffeur,
                        PlanDeRoute = resultat.chemin
                    };
                    client.Commandes.Add(cmd);
                    client.MontantAchatsCumule += prix;
                    historiqueCommandes.Add(cmd);
                    Console.WriteLine("Commande validée !");
                }
            }
            else
            {
                foreach (var c in historiqueCommandes) Console.WriteLine(c);
            }
            Console.ReadLine();
        }

        static void InitialiserDonnees()
        {
            listeClients.Add(new Client { Nom = "Amazon", Ville = "Paris", MontantAchatsCumule = 5000 });
            listeClients.Add(new Client { Nom = "Carrefour", Ville = "Lyon", MontantAchatsCumule = 12000 });
            listeClients.Add(new Client { Nom = "Fnac", Ville = "Bordeaux", MontantAchatsCumule = 300 });

            Salarie pdg = new Salarie { Nom = "Dupont", Poste = "PDG", Anciennete = 20 };
            organigramme = new Noeud<Salarie>(pdg);

            var dirOps = new Noeud<Salarie>(new Salarie { Nom = "Durand", Poste = "Directeur Ops", Anciennete = 10 });
            var dirRH = new Noeud<Salarie>(new Salarie { Nom = "Martin", Poste = "Directeur RH", Anciennete = 8 });

            organigramme.Enfants.Add(dirOps);
            organigramme.Enfants.Add(dirRH);

            dirOps.Enfants.Add(new Noeud<Salarie>(new Salarie { Nom = "Chauffeur 1", Poste = "Chauffeur", Anciennete = 2, TauxHoraireBase = 15 }));
            dirOps.Enfants.Add(new Noeud<Salarie>(new Salarie { Nom = "Chauffeur 2", Poste = "Chauffeur", Anciennete = 15, TauxHoraireBase = 15 }));
        }
    }
}