using PruebaC_sharp_DuanaOchoa.Data;
using PruebaC_sharp_DuanaOchoa.Models;

namespace PruebaC_sharp_DuanaOchoa.Services;

public class InspectorService
{
    private readonly Database _db;
    public InspectorService(Database db) { _db = db; }

    public string AddInspector(Inspector inspector)
    {
        if (_db.Inspectors.Any(i => i.Document == inspector.Document))
            return "The document already exists.";

        _db.Inspectors.Add(inspector);
        return "Inspector registered.";
    }

    public string UpdateInspector(int document, Inspector updated)
    {
        var inspector = _db.Inspectors.FirstOrDefault(i => i.Document == document);
        if (inspector == null) return "Inspector not found.";

        inspector.Name = updated.Name;
        inspector.Phone = updated.Phone;
        inspector.Email = updated.Email;
        inspector.InspectionType = updated.InspectionType;
        return "Inspector updated.";
    }
    
    public Inspector? FindInspector(int document) => _db.Inspectors.FirstOrDefault(i => i.Document == document);

    public List<Inspector> GetAllInspectors() => _db.Inspectors.ToList();
    public List<Inspector> GetInspectorsByType(string type) => _db.Inspectors.Where(i => i.InspectionType == type).ToList();

}