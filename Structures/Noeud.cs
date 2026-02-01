using System;
using System.Collections.Generic;
using System.Linq;

namespace Ngadjou
{
    public class Noeud<T>
    {
        public T Valeur { get; set; }
        public List<Noeud<T>> Enfants { get; set; }

        public Noeud(T valeur)
        {
            Valeur = valeur;
            Enfants = new List<Noeud<T>>();
        }

        public void Afficher(string indent = "", bool isLast = true)
        {
            Console.Write(indent);
            Console.Write(isLast ? "└─ " : "├─ ");
            Console.WriteLine(Valeur?.ToString() ?? string.Empty);

            indent += isLast ? "   " : "│  ";

            for (int i = 0; i < Enfants.Count; i++)
            {
                Enfants[i].Afficher(indent, i == Enfants.Count - 1);
            }
        }

        public Noeud<T>? Rechercher(Func<T, bool> predicat)
        {
            if (Valeur is not null && predicat(Valeur)) return this;
            foreach (var enfant in Enfants)
            {
                var resultat = enfant.Rechercher(predicat);
                if (resultat != null) return resultat;
            }
            return null;
        }

        public bool LicencierSalarie(Func<T, bool> predicat)
        {
            var salarieAVirer = Enfants.FirstOrDefault(e => predicat(e.Valeur));

            if (salarieAVirer != null)
            {
                var lEquipeOrpheline = salarieAVirer.Enfants;
                this.Enfants.AddRange(lEquipeOrpheline);
                this.Enfants.Remove(salarieAVirer);
                return true;
            }

            foreach (var enfant in Enfants)
            {
                bool estSupprime = enfant.LicencierSalarie(predicat);
                if (estSupprime) return true;
            }

            return false;
        }
    }
}
