using System.Collections.Generic;
using System.Linq;
using GesEtudiant.Entity;

namespace GesEtudiant.Repository.Implement
{
    public class EtudiantRepository : IEtudiantRepository
    {
        private readonly List<Etudiant> etudiants = new();
        private int compteur = 1;

        public void Insert(Etudiant etudiant)
        {
            etudiant.Id = compteur++;
            etudiants.Add(etudiant);
        }

        public List<Etudiant> SelectAll()
        {
            return etudiants;
        }

        public Etudiant? SelectById(int id)
        {
            return etudiants.FirstOrDefault(e => e.Id == id);
        }

        public bool Delete(int id)
        {
            var e = SelectById(id);
            if (e != null)
            {
                etudiants.Remove(e);
                return true;
            }
            return false;
        }
    }
}
