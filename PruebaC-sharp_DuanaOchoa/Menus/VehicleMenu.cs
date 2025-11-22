using PruebaC_sharp_DuanaOchoa.Models;
using PruebaC_sharp_DuanaOchoa.Services;

namespace PruebaC_sharp_DuanaOchoa.Menus;

public static class VehicleMenu
{
    public static void Show(VehicleService vehicleService, ClientService clientService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== VEHICLES MENU ===");
            Console.WriteLine("1. Add Vehicle");
            Console.WriteLine("2. Edit Vehicle");
            Console.WriteLine("3. List Vehicles by Client");
            Console.WriteLine("4. Search Vehicle by Plate");
            Console.WriteLine("0. Back");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Client Document: ");
                    if (!int.TryParse(Console.ReadLine(), out int clientDoc))
                    {
                        Console.WriteLine("Document must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }

                    if (clientService.FindClient(clientDoc) == null)
                    {
                        Console.WriteLine("Client not found.");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("Plate: ");
                    string plate = Console.ReadLine();
                    Console.Write("Brand: ");
                    string brand = Console.ReadLine();
                    Console.Write("Model: ");
                    string model = Console.ReadLine();

                    Console.Write("Year: ");
                    if (!int.TryParse(Console.ReadLine(), out int year))
                    {
                        Console.WriteLine("Year must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("Type (car/motorcycle): ");
                    string type = Console.ReadLine();

                    var vehicle = new Vehicle
                    {
                        Plate = plate,
                        Brand = brand,
                        Model = model,
                        Year = year,
                        VehicleType = type,
                        ClientDocument = clientDoc
                    };

                    Console.WriteLine(vehicleService.AddVehicle(vehicle));
                    Console.ReadLine();
                    break;

                case "2":
                    Console.Write("Plate of vehicle to edit: ");
                    string editPlate = Console.ReadLine();
                    var existing = vehicleService.FindVehicle(editPlate);
                    if (existing == null)
                    {
                        Console.WriteLine("Vehicle not found.");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("New Brand: ");
                    existing.Brand = Console.ReadLine();
                    Console.Write("New Model: ");
                    existing.Model = Console.ReadLine();

                    Console.Write("New Year: ");
                    if (!int.TryParse(Console.ReadLine(), out int newYear))
                    {
                        Console.WriteLine("Year must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }
                    existing.Year = newYear;

                    Console.Write("New Type (car/motorcycle): ");
                    existing.VehicleType = Console.ReadLine();

                    Console.WriteLine(vehicleService.UpdateVehicle(editPlate, existing));
                    Console.ReadLine();
                    break;

                case "3":
                    Console.Write("Client Document: ");
                    if (!int.TryParse(Console.ReadLine(), out int docList))
                    {
                        Console.WriteLine("Document must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }

                    var vehicles = vehicleService.GetVehiclesByClient(docList);
                    foreach (var v in vehicles)
                        Console.WriteLine($"{v.Plate} - {v.Brand} - {v.Model} - {v.Year} - {v.VehicleType}");
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    break;

                case "4":
                    Console.Write("Plate to search: ");
                    string searchPlate = Console.ReadLine();
                    var found = vehicleService.FindVehicle(searchPlate);
                    if (found != null)
                        Console.WriteLine($"{found.Plate} - {found.Brand} - {found.Model} - {found.Year} - {found.VehicleType}");
                    else
                        Console.WriteLine("Vehicle not found.");
                    Console.ReadLine();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid option. Press Enter to continue...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
