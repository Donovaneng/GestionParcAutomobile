using System;
using System.Collections.Generic;
using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Views
{
    // Vue console dédiée aux clients et à leur historique de location
    public class ClientView
    {
        // Affiche le menu de gestion des clients.
        public string AfficherMenu()
        {
            Console.WriteLine("\n=== GESTION DES CLIENTS ===");
            Console.WriteLine("1. Ajouter un client");
            Console.WriteLine("2. Lister tous les clients");
            Console.WriteLine("3. Consulter un client par ID");
            Console.WriteLine("4. Rechercher un client par nom");
            Console.WriteLine("5. Modifier un client");
            Console.WriteLine("6. Supprimer un client");
            Console.WriteLine("7. Historique des locations d'un client");
            Console.WriteLine("0. Retour");
            Console.Write("Choix : ");
            return (Console.ReadLine() ?? string.Empty).Trim();
        }

        // Saisit ou met à jour les informations d'un client.
        public Client SaisirClient(Client? existant = null)
        {
            Console.WriteLine(existant == null ? "\n--- Nouveau Client ---" : "\n--- Modifier Client ---");

            string nom = LireTexte("Nom : ", existant?.Nom);
            string prenom = LireTexte("Prenom : ", existant?.Prenom);
            string permis = LireTexte("Numero de permis : ", existant?.NumeroPermis);
            string telephone = LireTexte("Telephone : ", existant?.Telephone);

            return new Client
            {
                Id = existant?.Id ?? 0,
                Nom = nom,
                Prenom = prenom,
                NumeroPermis = permis,
                Telephone = telephone
            };
        }

        // Affiche les informations d'un client.
        public void AfficherClient(Client? c)
        {
            if (c == null)
            {
                AfficherErreur("Client introuvable.");
                return;
            }
            Console.WriteLine($"[#{c.Id}] {c.Nom} {c.Prenom} | Permis: {c.NumeroPermis} | Tel: {c.Telephone}");
        }

        // Affiche la liste des clients.
        public void AfficherListe(List<Client> clients)
        {
            Console.WriteLine("\n--- Clients ---");
            if (clients.Count == 0)
            {
                Console.WriteLine("Aucun client.");
                return;
            }
            foreach (var c in clients) AfficherClient(c);
        }

        // Affiche l'historique des locations d'un client donné (RF6).
        public void AfficherHistoriqueLocations(List<Location> locations)
        {
            Console.WriteLine("\n--- Historique des Locations du Client ---");
            if (locations.Count == 0)
            {
                Console.WriteLine("Aucune location pour ce client.");
                return;
            }
            foreach (var loc in locations)
            {
                Console.WriteLine($"Location #{loc.Id} | Vehicule #{loc.IdVehicule} | " +
                                  $"{loc.DateDebut:yyyy-MM-dd} -> {loc.DateFinPrevue:yyyy-MM-dd} | " +
                                  $"Retour: {(loc.DateRetour.HasValue ? loc.DateRetour.Value.ToString("yyyy-MM-dd") : "En cours")} | " +
                                  $"Montant: {loc.MontantTotal}");
            }
        }

        // Demande l'identifiant d'un client en précisant l'action en cours.
        public int LireId(string action)
        {
            while (true)
            {
                Console.Write($"ID du client ({action}) : ");
                if (int.TryParse(Console.ReadLine(), out int id)) return id;
                AfficherErreur("ID invalide.");
            }
        }

        // Lit un texte obligatoire (ou conserve la valeur existante en mode édition).
        public string LireTexte(string libelle, string? valeurParDefaut = null)
        {
            while (true)
            {
                Console.Write(valeurParDefaut != null ? $"{libelle}[{valeurParDefaut}] " : libelle);
                string saisie = (Console.ReadLine() ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(saisie)) return saisie;
                if (valeurParDefaut != null) return valeurParDefaut;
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
    }
}