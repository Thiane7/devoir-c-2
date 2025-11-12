using System.Collections.Generic;
using SchoolApp.Entity;
using SchoolApp.Repository.Interface;
using SchoolApp.Services.Interface;

namespace SchoolApp.Services.Implement
{
    public class EtudiantServiceImpl : IEtudiantService
    {
        private readonly IEtudiantRepository repository;

        public EtudiantServiceImpl(IEtudiantRepository repository)
        {
            this.repository = repository;
        }

        public void AjouterEtudiant(Etudiant etudiant)
        {
            repository.AjouterEtudiant(etudiant);
        }

        public List<Etudiant> ListerEtudiants() => repository.ListerEtudiants();

        public void SupprimerEtudiant(int id) => repository.SupprimerEtudiant(id);

        public void AjouterNoteAEtudiant(int idEtudiant, double valeurNote)
        {
            Note note = new Note { Valeur = valeurNote };
            repository.AjouterNote(idEtudiant, note);
        }

        public List<Note> ListerNotesEtudiant(int idEtudiant) =>
            repository.ListerNotesEtudiant(idEtudiant);

        public Etudiant MeilleurEtudiant() => repository.MeilleurEtudiant();

        public double MoyenneClasse() => repository.MoyenneClasse();
    }
}
