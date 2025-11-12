using System.Collections.Generic;
using SchoolApp.Entity;

namespace SchoolApp.Services.Interface
{
    public interface IEtudiantService
    {
        void AjouterEtudiant(Etudiant etudiant);
        List<Etudiant> ListerEtudiants();
        void SupprimerEtudiant(int id);
        void AjouterNoteAEtudiant(int idEtudiant, double valeurNote);
        List<Note> ListerNotesEtudiant(int idEtudiant);
        Etudiant MeilleurEtudiant();
        double MoyenneClasse();
    }
}


