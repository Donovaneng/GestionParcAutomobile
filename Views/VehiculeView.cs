using System;
using System.Collections.Generic;
using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Views
{
    // Vue console unique dédiée aux véhicules (RF1, RF5, RF6, RF7).
    // Responsabilité : afficher les menus/résultats et saisir les données clavier.
    public class VehiculeView
    {
        // Affiche le menu des actions véhicules et retourne le choix brut de l'utilisateur.
        public string AfficherMenu()
        {
            Console.WriteLine("\n=== GESTION DES VEHICULES ===");
            Console.WriteLine("1. Ajouter un vehicule");
            Console.WriteLine("2. Lister tous les vehicules");
            Console.WriteLine("3. Consulter un vehicule par ID");
            Console.WriteLine("4. Lister les vehicules disponibles");
            Console.WriteLine("5. Rechercher un vehicule (marque / modele / statut / prix max)");
            Console.WriteLine("6. Modifier un vehicule");
            Console.WriteLine("7. Supprimer un vehicule");
            Console.WriteLine("8. Enregistrer une maintenance");
            Console.WriteLine("9. Historique des locations d'un vehicule");
            Console.WriteLine("0. Retour");
            Console.Write("Choix : ");
            return (Console.ReadLine() ?? string.Empty).Trim();
        }

        // Construit un objet Vehicule à partir des saisies utilisateur.
        // Si 'existant' est fourni (cas d'une modification), garde les valeurs actuelles si l'utilisateur appuie sur Entrée.
        public Vehicule SaisirVehicule(Vehicule? existant = null)
        {
            Console.WriteLine(existant == null ? "\n--- Nouveau Vehicule ---" : "\n--- Modifier Vehicule ---");

            string immat = LireTexte("Immatriculation : ", existant?.Immatriculation);
            string marque = LireTexte("Marque : ", existant?.Marque);
            string modele = LireTexte("Modele : ", existant?.Modele);
            int annee = LireEntier("Annee : ", existant?.Annee);
            int km = LireEntier("Kilometrage : ", existant?.Kilometrage);
            decimal prix = LireDecimal("Prix par jour : ", existant?.PrixParJour);
            StatutVehicule statut = existant?.Statut ?? StatutVehicule.Disponible;

            if (existant != null)
            {
                statut = LireStatut("Statut (1=Disponible, 2=Loue, 3=EnMaintenance) : ", existant.Statut);
            }

            return new Vehicule
            {
                Id = existant?.Id ?? 0,
                Immatriculation = immat,
                Marque = marque,
                Modele = modele,
                Annee = annee,
                Kilometrage = km,
                PrixParJour = prix,
                Statut = statut
            };
        }

        // Récupère des filtres optionnels pour la recherche multicritère (RF5).
        // Un champ laissé vide vaut 'null' afin d'être ignoré par le filtre.
        public (string? marque, string? modele, StatutVehicule? statut, decimal? prixMax) SaisirCriteresRecherche()
        {
            Console.WriteLine("\n--- Recherche Multicritere Vehicule (Entree pour ignorer) ---");
            string marque = LireTexteOptionnel("Marque : ");
            string modele = LireTexteOptionnel("Modele : ");

            Console.Write("Statut (1=Disponible, 2=Loue, 3=EnMaintenance, vide=tous) : ");
            string saisieStatut = (Console.ReadLine() ?? string.Empty).Trim();
            StatutVehicule? statut = saisieStatut switch
            {
                "1" => StatutVehicule.Disponible,
                "2" => StatutVehicule.Loue,
                "3" => StatutVehicule.EnMaintenance,
                _ => null
            };

            Console.Write("Prix maximum par jour (vide=aucun) : ");
            string saisiePrix = (Console.ReadLine() ?? string.Empty).Trim();
            decimal? prixMax = decimal.TryParse(saisiePrix, out decimal p) ? p : null;

            return (
                string.IsNullOrWhiteSpace(marque) ? null : marque,
                string.IsNullOrWhiteSpace(modele) ? null : modele,
                statut,
                prixMax
            );
        }

        // Saisit les informations nécessaires à l'enregistrement d'une maintenance (RF7).
        public (string type, decimal cout) SaisirMaintenance()
        {
            Console.WriteLine("\n--- Nouvelle Maintenance ---");
            string type = LireTexte("Type d'intervention : ");
            decimal cout = LireDecimal("Cout : ");
            return (type, cout);
        }

        // Affiche les détails d'un véhicule ou un message d'erreur s'il est null.
        public void AfficherVehicule(Vehicule? v)
        {
            if (v == null)
            {
                AfficherErreur("Vehicule introuvable.");
                return;
            }

            Console.WriteLine($"[#{v.Id}] {v.Marque} {v.Modele} ({v.Annee}) | Immat: {v.Immatriculation} | " +
                              $"Km: {v.Kilometrage} | {v.PrixParJour}/j | Statut: {v.Statut}");
        }

        // Parcourt et affiche une collection de véhicules.
        public void AfficherListe(List<Vehicule> vehicules)
        {
            Console.WriteLine("\n--- Vehicules ---");
            if (vehicules.Count == 0)
            {
                Console.WriteLine("Aucun vehicule.");
                return;
            }
            foreach (var v in vehicules) AfficherVehicule(v);
        }

        // Affiche l'historique des locations associées à un véhicule (RF6).
        public void AfficherHistoriqueLocations(List<Location> locations)
        {
            Console.WriteLine("\n--- Historique des Locations du Vehicule ---");
            if (locations.Count == 0)
            {
                Console.WriteLine("Aucune location pour ce vehicule.");
                return;
            }
            foreach (var loc in locations)
            {
                Console.WriteLine($"Location #{loc.Id} | Client #{loc.IdClient} | " +
                                  $"{loc.DateDebut:yyyy-MM-dd} -> {loc.DateFinPrevue:yyyy-MM-dd} | " +
                                  $"Retour: {(loc.DateRetour.HasValue ? loc.DateRetour.Value.ToString("yyyy-MM-dd") : "En cours")} | " +
                                  $"Montant: {loc.MontantTotal}");
            }
        }

        // Boucle de saisie sécurisée pour un entier (avec valeur par défaut optionnelle).
        public int LireEntier(string libelle, int? valeurParDefaut = null)
        {
            while (true)
            {
                Console.Write(valeurParDefaut.HasValue ? $"{libelle}[{valeurParDefaut}] " : libelle);
                string saisie = (Console.ReadLine() ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(saisie) && valeurParDefaut.HasValue) return valeurParDefaut.Value;
                if (int.TryParse(saisie, out int val)) return val;
                AfficherErreur("Nombre entier invalide.");
            }
        }

        // Boucle de saisie sécurisée pour un décimal (prix, montant, coût).
        public decimal LireDecimal(string libelle, decimal? valeurParDefaut = null)
        {
            while (true)
            {
                Console.Write(valeurParDefaut.HasValue ? $"{libelle}[{valeurParDefaut}] " : libelle);
                string saisie = (Console.ReadLine() ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(saisie) && valeurParDefaut.HasValue) return valeurParDefaut.Value;
                if (decimal.TryParse(saisie, out decimal val)) return val;
                AfficherErreur("Montant invalide.");
            }
        }

        // Boucle de saisie d'une chaîne non vide (ou conservant la valeur par défaut).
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

        // Lit une chaîne pouvant être vide (utile pour les filtres de recherche).
        public string LireTexteOptionnel(string libelle)
        {
            Console.Write(libelle);
            return (Console.ReadLine() ?? string.Empty).Trim();
        }

        // Convertit le choix numérique (1, 2, 3) en valeur de l'énumération StatutVehicule.
        private StatutVehicule LireStatut(string libelle, StatutVehicule actuel)
        {
            while (true)
            {
                Console.Write($"{libelle}[{actuel}] ");
                string saisie = (Console.ReadLine() ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(saisie)) return actuel;
                if (saisie == "1") return StatutVehicule.Disponible;
                if (saisie == "2") return StatutVehicule.Loue;
                if (saisie == "3") return StatutVehicule.EnMaintenance;
                AfficherErreur("Choix de statut invalide.");
            }
        }

        // Affiche un message de confirmation standard.
        public void AfficherSucces(string message) => Console.WriteLine($"\n[OK] {message}");

        // Affiche un message d'erreur en rouge puis rétablit la couleur normale de la console.
        public void AfficherErreur(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Erreur] {message}");
            Console.ResetColor();
        }
    }
}