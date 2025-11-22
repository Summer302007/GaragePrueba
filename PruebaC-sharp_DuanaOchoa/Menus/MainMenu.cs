using PruebaC_sharp_DuanaOchoa.Services;

namespace PruebaC_sharp_DuanaOchoa.Menus;

public class MainMenu
{
    public static void Show(ClientService clientService, VehicleService vehicleService, InspectorService inspectorService, AppointmentService appointmentService, EmailService emailService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== TECHNICAL REVIEW CENTER ===");
            Console.WriteLine("1. Clients");
            Console.WriteLine("2. Vehicles");
            Console.WriteLine("3. Inspectors");
            Console.WriteLine("4. Appointments");
            Console.WriteLine("0. Exit");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ClientMenu.Show(clientService);
                    break;
                case "2":
                    VehicleMenu.Show(vehicleService, clientService);
                    break;
                case "3":
                    InspectorMenu.Show(inspectorService);
                    break;
                case "4":
                    AppointmentMenu.Show(appointmentService, vehicleService, inspectorService, clientService, emailService);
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