using System;
using System.Collections.Generic;
using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Views
{
    // Vue console dédiée à la gestion des maintenances (RF7).
    public class MaintenanceView
    {
        // Affiche le menu des actions maintenance.
        public string AfficherMenu()
        {
            Console.WriteLine("\n=== GESTION DES MAINTENANCES ===");
            Console.WriteLine("1. Enregistrer une maintenance");
            Console.WriteLine("2. Lister toutes les maintenances");
            Console.WriteLine("3. Consulter les maintenances d'un vehicule");
            Console.WriteLine("4. Terminer une maintenance (vehicule → Disponible)");
            Console.WriteLine("0. Retour");
            Console.Write("Choix : ");
            return (Console.ReadLine() ?? string.Empty).Trim();
        }

        // Saisit les informations d'une nouvelle maintenance.
        public (string type, decimal cout) SaisirMaintenance()
        {
            Console.WriteLine("\n--- Nouvelle Maintenance ---");
            string type = LireTexte("Type d'intervention : ");
            decimal cout = LireDecimal("Cout : ");
            return (type, cout);
        }

        // Affiche une maintenance.
        public void AfficherMaintenance(Maintenance? m)
        {
            if (m == null)
            {
                AfficherErreur("Maintenance introuvable.");
                return;
            }
            Console.WriteLine($"[#{m.Id}] Vehicule #{m.IdVehicule} | {m.Type} | {m.Date:yyyy-MM-dd} | Cout: {m.Cout:C}");
        }

        // Affiche la liste des maintenances.
        public void AfficherListe(List<Maintenance> maintenances)
        {
            Console.WriteLine("\n--- Maintenances ---");
            if (maintenances.Count == 0)
            {
                Console.WriteLine("Aucune maintenance enregistree.");
                return;
            }
            foreach (var m in maintenances) AfficherMaintenance(m);
        }

        // Affiche un tableau récapitulatif des maintenances.
        public void AfficherTableau(List<Maintenance> maintenances)
        {
            Console.WriteLine("\n--- Maintenances ---");
            if (maintenances.Count == 0)
            {
                Console.WriteLine("Aucune maintenance enregistree.");
                return;
            }

            // En-têtes avec alignement
            string header = string.Format("{0,-6}  {1,-14}  {2,-18}  {3,-10}  {4,12}", "ID", "Date", "Type", "Vehicule", "Coût");
            Console.WriteLine(header);
            Console.WriteLine(new string('-', 60));

            foreach (var m in maintenances)
            {
                string line = string.Format("{0,-6}  {1,-14}  {2,-18}  #{3,-10}  {4,12:C}", m.Id, m.Date.ToString("yyyy-MM-dd"), m.Type, m.IdVehicule, m.Cout);
                Console.WriteLine(line);
            }

            decimal total = maintenances.Sum(m => m.Cout);
            string totalLine = string.Format("{0,-44}  {1,12:C}", "Total", total);
            Console.WriteLine(new string('-', 60));
            Console.WriteLine(totalLine);
        }

        // Affiche le coût total des maintenances.
        public void AfficherCoutTotal(decimal coutTotal)
        {
            Console.WriteLine($"\nCoût total des maintenances : {coutTotal:C}");
        }

        // Lecture d'un entier.
        public int LireEntier(string libelle)
        {
            while (true)
            {
                Console.Write(libelle);
                if (int.TryParse(Console.ReadLine(), out int val)) return val;
                AfficherErreur("Nombre entier invalide.");
            }
        }

        // Lecture d'un decimal.
        public decimal LireDecimal(string libelle)
        {
            while (true)
            {
                Console.Write(libelle);
                string saisie = (Console.ReadLine() ?? string.Empty).Trim();
                if (decimal.TryParse(saisie, out decimal val)) return val;
                AfficherErreur("Montant invalide.");
            }
        }

        // Lecture de texte obligatoire.
        public string LireTexte(string libelle)
        {
            while (true)
            {
                Console.Write(libelle);
                string saisie = (Console.ReadLine() ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(saisie)) return saisie;
                AfficherErreur("Ce champ est obligatoire.");
            }
        }

        public void AfficherSucces(string message) => Console.WriteLine($"\n[OK] {message}");

        public void AfficherErreur(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Erreur] {message}");
            Console.ResetColor();
        }

        // Pause pour lecture.
        public void Pause()
        {
            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
        }
    }
}