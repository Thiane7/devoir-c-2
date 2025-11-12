using System.Collections.Generic;
using System.Linq;

namespace SchoolApp.Entity
{
    public class Etudiant
    {
        public int Id { get; set; }
        public string NomComplet { get; set; }
        public List<Note> Notes { get; set; } = new List<Note>();

        public double CalculerMoyenne()
        {
            if (Notes.Count == 0) return 0;
            return Notes.Average(n => n.Valeur);
        }

        public override string ToString()
        {
            return $"ID: {Id} | Nom: {NomComplet} | Moyenne: {CalculerMoyenne():0.00}";
        }
    }
}
