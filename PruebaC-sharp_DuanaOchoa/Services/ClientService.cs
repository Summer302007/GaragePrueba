using PruebaC_sharp_DuanaOchoa.Data;
using PruebaC_sharp_DuanaOchoa.Models;

namespace PruebaC_sharp_DuanaOchoa.Services;

public class ClientService
{
    private readonly Database _db;
    public ClientService(Database db) { _db = db; }
    
    public string AddClient(Client client)
    {
        if (string.IsNullOrWhiteSpace(client.Name))
            return "Client name cannot be empty.";

        if (!long.TryParse(client.Phone, out _))
            return "Phone must contain only numbers.";

        if (string.IsNullOrWhiteSpace(client.Email) || !client.Email.Contains("@") || !client.Email.Contains("."))
            return "Invalid email format.";

        if (_db.Clients.Any(c => c.Document == client.Document))
            return "The document already exists.";

        _db.Clients.Add(client);
        return "Client registered successfully.";
    }

    public string UpdateClient(int document, Client updated)
    {
        var client = _db.Clients.FirstOrDefault(c => c.Document == document);
        if (client == null) return "Client not found.";

        if (!long.TryParse(updated.Phone, out _))
            return "Phone must contain only numbers.";

        if (string.IsNullOrWhiteSpace(updated.Email) || !updated.Email.Contains("@") || !updated.Email.Contains("."))
            return "Invalid email format.";

        client.Name = updated.Name;
        client.Phone = updated.Phone;
        client.Email = updated.Email;
        client.Address = updated.Address;
        return "Client updated.";
    }

    public List<Client> GetAllClients() => _db.Clients.ToList();
    public Client FindClient(int document) => _db.Clients.FirstOrDefault(c => c.Document == document);

}