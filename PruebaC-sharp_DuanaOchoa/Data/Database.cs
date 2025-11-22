using PruebaC_sharp_DuanaOchoa.Models;
using PruebaC_sharp_DuanaOchoa.Services;

namespace PruebaC_sharp_DuanaOchoa.Data;

public class Database
{
    public List<Client> Clients { get; set; } = new List<Client>();
    public List<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    public List<Inspector> Inspectors { get; set; } = new List<Inspector>();
    public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    public List<EmailLog> EmailLogs { get; set; } = new List<EmailLog>();
    public int AppointmentCounter { get; set; } = 1;
}