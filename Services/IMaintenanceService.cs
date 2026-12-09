using System;
using System.Collections.Generic;
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;

namespace GestionParcAutomobile.Services;

public interface IMaintenanceService
{
    void EnregistrerMaintenance(int idVehicule, string type, decimal cout);
    List<Maintenance> GetAll();
    List<Maintenance> GetByVehicule(int idVehicule);
    Maintenance GetById(int id);
    void MarquerTerminee(int idMaintenance);
    decimal GetCoutTotal();
}