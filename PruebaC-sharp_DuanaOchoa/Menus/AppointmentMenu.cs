using System;
using PruebaC_sharp_DuanaOchoa.Models;
using PruebaC_sharp_DuanaOchoa.Services;

namespace PruebaC_sharp_DuanaOchoa.Menus;

public static class AppointmentMenu
{
    public static void Show(AppointmentService appointmentService, VehicleService vehicleService, InspectorService inspectorService, ClientService clientService, EmailService emailService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== APPOINTMENTS MENU ===");
            Console.WriteLine("1. Schedule Appointment");
            Console.WriteLine("2. Cancel Appointment");
            Console.WriteLine("3. Mark Appointment as Completed");
            Console.WriteLine("4. List Appointments by Client");
            Console.WriteLine("5. List Appointments by Vehicle");
            Console.WriteLine("6. List Appointments by Inspector");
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

                    var client = clientService.FindClient(clientDoc);
                    if (client == null)
                    {
                        Console.WriteLine("Client not found.");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("Vehicle Plate: ");
                    string plate = Console.ReadLine();
                    var vehicle = vehicleService.FindVehicle(plate);
                    if (vehicle == null)
                    {
                        Console.WriteLine("Vehicle not found.");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("Inspector Document: ");
                    if (!int.TryParse(Console.ReadLine(), out int inspectorDoc))
                    {
                        Console.WriteLine("Inspector document must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }

                    var inspector = inspectorService.FindInspector(inspectorDoc);
                    if (inspector == null)
                    {
                        Console.WriteLine("Inspector not found.");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("Date and Time (yyyy-MM-dd HH:mm): ");
                    if (!DateTime.TryParse(Console.ReadLine(), out var dateTime))
                    {
                        Console.WriteLine("Invalid date. Press Enter...");
                        Console.ReadLine();
                        break;
                    }

                    var appointment = new Appointment
                    {
                        ClientDocument = clientDoc,
                        VehiclePlate = plate,
                        InspectorDocument = inspectorDoc,
                        DateTime = dateTime,
                        Status = "Scheduled"
                    };

                    Console.WriteLine(appointmentService.ScheduleAppointment(appointment, vehicle, inspector));
                    emailService.SendEmail(client.Email, "Appointment Confirmation", $"Your appointment for vehicle {plate} with inspector {inspector.Name} is scheduled at {dateTime}.");
                    Console.ReadLine();
                    break;

                case "2":
                    Console.Write("Appointment ID to cancel: ");
                    if (!int.TryParse(Console.ReadLine(), out int cancelId))
                    {
                        Console.WriteLine("ID must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }
                    Console.WriteLine(appointmentService.CancelAppointment(cancelId));
                    Console.ReadLine();
                    break;

                case "3":
                    Console.Write("Appointment ID to complete: ");
                    if (!int.TryParse(Console.ReadLine(), out int completeId))
                    {
                        Console.WriteLine("ID must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }
                    Console.WriteLine(appointmentService.CompleteAppointment(completeId));
                    Console.ReadLine();
                    break;

                case "4":
                    Console.Write("Client Document: ");
                    if (!int.TryParse(Console.ReadLine(), out int clientList))
                    {
                        Console.WriteLine("Document must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }

                    var byClient = appointmentService.GetAppointmentsByClient(clientList);
                    foreach (var a in byClient)
                        Console.WriteLine($"{a.Id} - {a.VehiclePlate} - {a.InspectorDocument} - {a.DateTime} - {a.Status}");
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    break;

                case "5":
                    Console.Write("Vehicle Plate: ");
                    string vehicleSearch = Console.ReadLine();
                    var byVehicle = appointmentService.GetAppointmentsByVehicle(vehicleSearch);
                    foreach (var a in byVehicle)
                        Console.WriteLine($"{a.Id} - {a.ClientDocument} - {a.InspectorDocument} - {a.DateTime} - {a.Status}");
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    break;

                case "6":
                    Console.Write("Inspector Document: ");
                    if (!int.TryParse(Console.ReadLine(), out int inspectorList))
                    {
                        Console.WriteLine("Inspector document must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }

                    var byInspector = appointmentService.GetAppointmentsByInspector(inspectorList);
                    foreach (var a in byInspector)
                        Console.WriteLine($"{a.Id} - {a.ClientDocument} - {a.VehiclePlate} - {a.DateTime} - {a.Status}");
                    Console.WriteLine("Press Enter to continue...");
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
