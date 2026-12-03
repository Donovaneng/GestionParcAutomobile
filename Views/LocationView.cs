using System;
using System.Collections.Generic;
using System.Globalization;
using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Views
{
    public class LocationView
    {
        //menu principal des locations.
        public string AfficherMenu()
        {
            Console.WriteLine("\n=== GESTION DES LOCATIONS ===");
            Console.WriteLine("1. Creer une location");
            Console.WriteLine("2. Enregistrer le retour d'un vehicule");
            Console.WriteLine("3. Lister les locations en cours");
            Console.WriteLine("4. Afficher les statistiques (CA total et locations en cours)");
            Console.WriteLine("0. Retour");
            Console.Write("Choix : ");
            return (Console.ReadLine() ?? string.Empty).Trim();
        }

        // Récupère les identifiants et dates nécessaires pour démarrer une location
        public (int idClient, int idVehicule, DateTime dateDebut, DateTime dateFinPrevue) SaisirNouvelleLocation()
        {
            Console.WriteLine("\n--- Nouvelle Location ---");
            int idClient = LireEntier("ID du client : ");
            int idVehicule = LireEntier("ID du vehicule : ");
            DateTime dateDebut = LireDate("Date de debut (AAAA-MM-JJ) : ");
            DateTime dateFin = LireDate("Date de fin prevue (AAAA-MM-JJ) : ");
            return (idClient, idVehicule, dateDebut, dateFin);
        }
        // Saisit la date effective de retour d'un véhicule
        public DateTime SaisirDateRetour()
        {
            return LireDate("Date de retour effective (AAAA-MM-JJ) : ");
        }
        // Affiche le résumé d'une location.
        public void AfficherLocation(Location loc)
        {
            Console.WriteLine($"Location #{loc.Id} | Client #{loc.IdClient} | Vehicule #{loc.IdVehicule} | " +
                              $"Debut: {loc.DateDebut:yyyy-MM-dd} | Fin prevue: {loc.DateFinPrevue:yyyy-MM-dd} | " +
                              $"Montant: {loc.MontantTotal}");
        }

        // Affiche la liste des locations actuellement en cours.
        public void AfficherLocations(List<Location> locations)
        {
            Console.WriteLine("\n--- Locations en Cours ---");
            if (locations.Count == 0)
            {
                Console.WriteLine("Aucune location en cours.");
                return;
            }
            foreach (var loc in locations) AfficherLocation(loc);
        }

        // Affiche les indicateurs globaux
        public void AfficherStatistiques(decimal chiffreAffairesTotal, int nombreLocationsEnCours)
        {
            Console.WriteLine("\n--- Statistiques ---");
            Console.WriteLine($"Chiffre d'affaires total : {chiffreAffairesTotal}");
            Console.WriteLine($"Nombre de locations en cours : {nombreLocationsEnCours}");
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

        //la date au format AAAA-MM-JJ 
        public DateTime LireDate(string libelle)
        {
            while (true)
            {
                Console.Write(libelle);
                string saisie = (Console.ReadLine() ?? string.Empty).Trim();
                if (DateTime.TryParseExact(saisie, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }
                AfficherErreur("Format de date attendu : AAAA-MM-JJ (ex: 2026-12-10).");
            }
        }

        public void AfficherSucces(string message) => Console.WriteLine($"\n[OK] {message}");

        public void AfficherErreur(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Erreur] {message}");
            Console.ResetColor();
        }
    }
}