using System.Collections.Generic;
using SchoolApp.Entity;

namespace SchoolApp.Repository.Interface
{
    public interface IEtudiantRepository
    {
        void AjouterEtudiant(Etudiant etudiant);
        List<Etudiant> ListerEtudiants();
        Etudiant RechercherEtudiantParId(int id);
        void SupprimerEtudiant(int id);
        void AjouterNote(int idEtudiant, Note note);
        List<Note> ListerNotesEtudiant(int idEtudiant);
        Etudiant MeilleurEtudiant();
        double MoyenneClasse();
    }
}
