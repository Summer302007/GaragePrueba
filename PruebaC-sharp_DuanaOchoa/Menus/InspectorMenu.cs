using System;
using PruebaC_sharp_DuanaOchoa.Models;
using PruebaC_sharp_DuanaOchoa.Services;

namespace PruebaC_sharp_DuanaOchoa.Menus;

public static class InspectorMenu
{
    public static void Show(InspectorService inspectorService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== INSPECTORS MENU ===");
            Console.WriteLine("1. Add Inspector");
            Console.WriteLine("2. Edit Inspector");
            Console.WriteLine("3. List Inspectors");
            Console.WriteLine("4. Filter by Inspection Type");
            Console.WriteLine("0. Back");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Document: ");
                    if (!int.TryParse(Console.ReadLine(), out int doc))
                    {
                        Console.WriteLine("Document must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Phone: ");
                    if (!int.TryParse(Console.ReadLine(), out int phone))
                    {
                        Console.WriteLine("Phone must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("Email: ");
                    string email = Console.ReadLine();

                    Console.Write("Inspection Type (light/heavy/motorcycle): ");
                    string type = Console.ReadLine();

                    var inspector = new Inspector
                    {
                        Document = doc,
                        Name = name,
                        Phone = phone,
                        Email = email,
                        InspectionType = type
                    };

                    Console.WriteLine(inspectorService.AddInspector(inspector));
                    Console.ReadLine();
                    break;

                case "2":
                    Console.Write("Document of inspector to edit: ");
                    if (!int.TryParse(Console.ReadLine(), out int editDoc))
                    {
                        Console.WriteLine("Document must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }

                    var existing = inspectorService.FindInspector(editDoc);
                    if (existing == null)
                    {
                        Console.WriteLine("Inspector not found.");
                        Console.ReadLine();
                        break;
                    }

                    Console.Write("New Name: ");
                    existing.Name = Console.ReadLine();

                    Console.Write("New Phone: ");
                    if (!int.TryParse(Console.ReadLine(), out int newPhone))
                    {
                        Console.WriteLine("Phone must be numeric. Press Enter...");
                        Console.ReadLine();
                        break;
                    }
                    existing.Phone = newPhone;

                    Console.Write("New Email: ");
                    existing.Email = Console.ReadLine();

                    Console.Write("New Inspection Type (light/heavy/motorcycle): ");
                    existing.InspectionType = Console.ReadLine();

                    Console.WriteLine(inspectorService.UpdateInspector(editDoc, existing));
                    Console.ReadLine();
                    break;

                case "3":
                    var allInspectors = inspectorService.GetAllInspectors();
                    foreach (var i in allInspectors)
                        Console.WriteLine($"{i.Document} - {i.Name} - {i.Phone} - {i.Email} - {i.InspectionType}");
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    break;

                case "4":
                    Console.Write("Inspection Type to filter: ");
                    string filterType = Console.ReadLine();
                    var filtered = inspectorService.GetInspectorsByType(filterType);
                    foreach (var i in filtered)
                        Console.WriteLine($"{i.Document} - {i.Name} - {i.Phone} - {i.Email} - {i.InspectionType}");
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
