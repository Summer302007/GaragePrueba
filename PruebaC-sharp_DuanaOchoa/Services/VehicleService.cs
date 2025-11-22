using PruebaC_sharp_DuanaOchoa.Data;
using PruebaC_sharp_DuanaOchoa.Models;

namespace PruebaC_sharp_DuanaOchoa.Services;

public class VehicleService
{
    private readonly Database _db;
    public VehicleService(Database db) { _db = db; }

    public string AddVehicle(Vehicle vehicle)
    {
        if (_db.Vehicles.Any(v => v.Plate == vehicle.Plate))
            return "The plate already exists.";

        _db.Vehicles.Add(vehicle);
        return "Vehicle registered.";
    }

    public string UpdateVehicle(string plate, Vehicle updated)
    {
        var vehicle = _db.Vehicles.FirstOrDefault(v => v.Plate == plate);
        if (vehicle == null) return "Vehicle not found.";

        vehicle.Brand = updated.Brand;
        vehicle.Model = updated.Model;
        vehicle.Year = updated.Year;
        vehicle.VehicleType = updated.VehicleType;
        return "Vehicle updated.";
    }

    public Vehicle FindVehicle(string plate) => _db.Vehicles.FirstOrDefault(v => v.Plate == plate);
    public List<Vehicle> GetVehiclesByClient(int document) => _db.Vehicles.Where(v => v.ClientDocument == document).ToList();
}