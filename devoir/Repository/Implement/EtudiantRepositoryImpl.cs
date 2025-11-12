using System;
using System.Collections.Generic;
using System.Linq;
using SchoolApp.Entity;
using SchoolApp.Repository.Interface;

namespace SchoolApp.Repository.Implement
{
    public class EtudiantRepositoryImpl : IEtudiantRepository
    {
        private List<Etudiant> etudiants = new List<Etudiant>();
        private int compteurId = 1;

        public void AjouterEtudiant(Etudiant etudiant)
        {
            etudiant.Id = compteurId++;
            etudiants.Add(etudiant);
        }

        public List<Etudiant> ListerEtudiants() => etudiants;

        public Etudiant RechercherEtudiantParId(int id) =>
            etudiants.FirstOrDefault(e => e.Id == id);

        public void SupprimerEtudiant(int id)
        {
            var etudiant = RechercherEtudiantParId(id);
            if (etudiant != null)
                etudiants.Remove(etudiant);
        }

        public void AjouterNote(int idEtudiant, Note note)
        {
            var e = RechercherEtudiantParId(idEtudiant);
            if (e != null)
                e.Notes.Add(note);
        }

        public List<Note> ListerNotesEtudiant(int idEtudiant)
        {
            var e = RechercherEtudiantParId(idEtudiant);
            return e != null ? e.Notes : new List<Note>();
        }

        public Etudiant MeilleurEtudiant()
        {
            if (etudiants.Count == 0) return null;
            return etudiants.OrderByDescending(e => e.CalculerMoyenne()).First();
        }

        public double MoyenneClasse()
        {
            if (etudiants.Count == 0) return 0;
            return etudiants.Average(e => e.CalculerMoyenne());
        }
    }
}
