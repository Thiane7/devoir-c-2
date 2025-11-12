using System;
using System.Collections.Generic;
using SchoolApp.Entity;
using SchoolApp.Services.Interface;

namespace SchoolApp.View
{
    public class ConsoleView
    {
        private readonly IEtudiantService service;

        public ConsoleView(IEtudiantService service)
        {
            this.service = service;
        }

        private int Menu()
        {
            Console.WriteLine("\n=== Gestion des Étudiants ===");
            Console.WriteLine("1. Ajouter un étudiant");
            Console.WriteLine("2. Afficher les étudiants");
            Console.WriteLine("3. Ajouter une note à un étudiant");
            Console.WriteLine("4. Afficher les notes d’un étudiant");
            Console.WriteLine("5. Supprimer un étudiant");
            Console.WriteLine("6. Afficher le meilleur étudiant");
            Console.WriteLine("7. Afficher la moyenne de la classe");
            Console.WriteLine("8. Quitter");
            Console.Write("Choisissez une option: ");
            return int.Parse(Console.ReadLine());
        }

        public void Demarrer()
        {
            int choix;
            do
            {
                choix = Menu();
                switch (choix)
                {
                    case 1:
                        Console.Write("Nom complet: ");
                        string nom = Console.ReadLine();
                        service.AjouterEtudiant(new Etudiant { NomComplet = nom });
                        break;

                    case 2:
                        foreach (var e in service.ListerEtudiants())
                            Console.WriteLine(e);
                        break;

                    case 3:
                        Console.Write("ID Étudiant: ");
                        int idNote = int.Parse(Console.ReadLine());
                        Console.Write("Note: ");
                        double val = double.Parse(Console.ReadLine());
                        service.AjouterNoteAEtudiant(idNote, val);
                        break;

                    case 4:
                        Console.Write("ID Étudiant: ");
                        int idNotes = int.Parse(Console.ReadLine());
                        var notes = service.ListerNotesEtudiant(idNotes);
                        if (notes.Count == 0)
                            Console.WriteLine("Aucune note trouvée.");
                        else
                            notes.ForEach(n => Console.WriteLine(n));
                        break;

                    case 5:
                        Console.Write("ID Étudiant à supprimer: ");
                        int idSup = int.Parse(Console.ReadLine());
                        service.SupprimerEtudiant(idSup);
                        break;

                    case 6:
                        var meilleur = service.MeilleurEtudiant();
                        Console.WriteLine(meilleur != null ? $"⭐ {meilleur}" : "Aucun étudiant trouvé.");
                        break;

                    case 7:
                        Console.WriteLine($"Moyenne de la classe: {service.MoyenneClasse():0.00}");
                        break;

                    case 8:
                        Console.WriteLine("👋 Fin du programme !");
                        break;

                    default:
                        Console.WriteLine("Option invalide !");
                        break;
                }

            } while (choix != 8);
        }
    }
}
