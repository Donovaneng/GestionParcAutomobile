using GestionParcAutomobile.Controllers;
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;
using GestionParcAutomobile.Services;
using GestionParcAutomobile.Views;
using GestionParcAutomobile.Api;

namespace GestionParcAutomobile;

class Program
{
    static async Task Main(string[] args)
    {
        // 1. Repositories (in-memory)
        var clientRepo = new ClientRepository();
        var vehiculeRepo = new VehiculeRepository();
        var locationRepo = new LocationRepository();
        var maintenanceRepo = new MaintenanceRepository();

        // 2. Services
        var clientService = new ClientService(clientRepo, locationRepo);
        var vehiculeService = new VehiculeService(vehiculeRepo, locationRepo, maintenanceRepo);
        var locationService = new LocationService(locationRepo, clientRepo, vehiculeRepo);
        var maintenanceService = new MaintenanceService(maintenanceRepo, vehiculeRepo, locationRepo);
        var statsService = new StatistiquesService(vehiculeRepo, clientRepo, locationRepo, maintenanceRepo);

        // 3. Views
        var clientView = new ClientView();
        var vehiculeView = new VehiculeView();
        var locationView = new LocationView();

        // 4. Controllers
        var clientController = new ClientController(clientView, clientService, locationService);
        var vehiculeController = new VehiculeController(vehiculeView, vehiculeService, maintenanceService, locationService);
        var locationController = new LocationController(locationView, locationService);

        // 5. Démarrer l'API REST en arrière-plan
        var apiTask = ApiRest.Demarrer(
            vehiculeService,
            clientService,
            locationService,
            maintenanceService,
            maintenanceRepo,
            "http://localhost:5000");

        Console.WriteLine("API REST démarrée sur http://localhost:5000");
        Console.WriteLine("Appuyez sur Entrée pour afficher le menu principal...");
        Console.ReadLine();

        // 6. Menu principal console
        bool quitter = false;
        while (!quitter)
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════╗");
            Console.WriteLine("║   GESTION PARC AUTOMOBILE - MENU PRINCIPAL ║");
            Console.WriteLine("╠═══════════════════════════════════════════╣");
            Console.WriteLine("║ 1. Gestion des Véhicules                   ║");
            Console.WriteLine("║ 2. Gestion des Clients                     ║");
            Console.WriteLine("║ 3. Gestion des Locations                   ║");
            Console.WriteLine("║ 4. Statistiques & Rapports                 ║");
            Console.WriteLine("║ 0. Quitter                                 ║");
            Console.WriteLine("╚═══════════════════════════════════════════╝");
            Console.Write("Choix : ");

            var choix = (Console.ReadLine() ?? string.Empty).Trim();

            switch (choix)
            {
                case "1":
                    vehiculeController.Executer();
                    break;
                case "2":
                    clientController.Executer();
                    break;
                case "3":
                    locationController.Executer();
                    break;
                case "4":
                    AfficherStatistiques(statsService);
                    break;
                case "0":
                    quitter = true;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n[Erreur] Choix invalide.");
                    Console.ResetColor();
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    break;
            }
        }

        Console.WriteLine("\nAu revoir !");
    }

    static void AfficherStatistiques(IStatistiquesService stats)
    {
        Console.Clear();
        Console.WriteLine("=== STATISTIQUES & RAPPORTS ===\n");

        Console.WriteLine("--- Parc Véhicules ---");
        Console.WriteLine($"Taux d'occupation : {stats.TauxOccupation():F1}%");
        Console.WriteLine($"Prix moyen/jour : {stats.PrixMoyenParJour():C}");

        var repartition = stats.RepartitionParStatut();
        foreach (var kvp in repartition.OrderBy(k => k.Key))
            Console.WriteLine($"  {kvp.Key} : {kvp.Value}");

        Console.WriteLine("\n--- Top 5 Véhicules (CA) ---");
        foreach (var s in stats.ChiffreAffairesParVehicule().Take(5))
            Console.WriteLine($"  #{s.IdVehicule} {s.Libelle} ({s.Immatriculation}) : {s.NombreLocations} loc, {s.JoursLoues} jours, {s.ChiffreAffaires:C}");

        Console.WriteLine("\n--- Top 5 Clients ---");
        foreach (var c in stats.MeilleursClients(5))
            Console.WriteLine($"  #{c.IdClient} {c.NomComplet} : {c.NombreLocations} loc, {c.MontantDepense:C}");

        Console.WriteLine("\n--- Rentabilité par véhicule ---");
        foreach (var b in stats.BilanParVehicule())
            Console.WriteLine($"  #{b.IdVehicule} {b.Libelle} : Revenus {b.Revenus:C} - Coûts {b.CoutsMaintenance:C} = {b.Benefice:C}");

        Console.WriteLine("\nAppuyez sur une touche pour retourner au menu...");
        Console.ReadKey();
    }
}