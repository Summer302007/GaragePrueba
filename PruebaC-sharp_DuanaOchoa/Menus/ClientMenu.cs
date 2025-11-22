using PruebaC_sharp_DuanaOchoa.Models;
using PruebaC_sharp_DuanaOchoa.Services;

namespace PruebaC_sharp_DuanaOchoa.Menus;

public class ClientMenu
{
   public static void Show(ClientService clientService)
   {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== CLIENTS MENU ===");
            Console.WriteLine("1. Add Client");
            Console.WriteLine("2. Edit Client");
            Console.WriteLine("3. List Clients");
            Console.WriteLine("0. Back");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Document: ");
                    string inputDoc = Console.ReadLine();
                    if (!int.TryParse(inputDoc, out int doc))
                    {
                        Console.WriteLine("The document must be a numeric value. Press Enter to continue...");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Phone: ");
                    string phone = Console.ReadLine();
                    Console.Write("Email: ");
                    string email = Console.ReadLine();
                    Console.Write("Address: ");
                    string address = Console.ReadLine();

                    var client = new Client { Document = doc, Name = name, Phone = phone, Email = email, Address = address };
                    Console.WriteLine(clientService.AddClient(client));
                    Console.ReadLine();
                    break;

                case "2":
                    Console.Write("Document of client to edit: ");
                    string editInput = Console.ReadLine();
                    if (!int.TryParse(editInput, out int editDoc))
                    {
                        Console.WriteLine("The document must be a numeric value. Press Enter to continue...");
                        Console.ReadLine();
                        break;
                    }

                    var existing = clientService.FindClient(editDoc);
                    if (existing == null)
                    {
                        Console.WriteLine("Client not found.");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("New Name: ");
                    existing.Name = Console.ReadLine();
                    Console.Write("New Phone: ");
                    existing.Phone = Console.ReadLine();
                    Console.Write("New Email: ");
                    existing.Email = Console.ReadLine();
                    Console.Write("New Address: ");
                    existing.Address = Console.ReadLine();

                    Console.WriteLine(clientService.UpdateClient(editDoc, existing));
                    Console.ReadLine();
                    break;

                case "3":
                    var allClients = clientService.GetAllClients();
                    foreach (var c in allClients)
                        Console.WriteLine($"{c.Document} - {c.Name} - {c.Phone} - {c.Email} - {c.Address}");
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
