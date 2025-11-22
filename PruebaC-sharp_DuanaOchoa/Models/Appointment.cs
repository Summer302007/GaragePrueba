namespace PruebaC_sharp_DuanaOchoa.Models;

public class Appointment
{
    public int Id { get; set; } 
    public int ClientDocument { get; set; } 
    public string VehiclePlate { get; set; } 
    public int InspectorDocument { get; set; }
    public DateTime DateTime { get; set; }
    public string Status { get; set; } 
}
