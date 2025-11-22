using PruebaC_sharp_DuanaOchoa.Data;
using PruebaC_sharp_DuanaOchoa.Models;

namespace PruebaC_sharp_DuanaOchoa.Services;

public class AppointmentService
{
    private readonly Database _db;
        public AppointmentService(Database db) { _db = db; }

        public string ScheduleAppointment(
            Appointment appointment,
            Vehicle vehicle,
            Inspector inspector)
        {
            if (_db.Appointments.Any(a => a.InspectorDocument == appointment.InspectorDocument &&
                                          a.DateTime == appointment.DateTime &&
                                          a.Status == "Scheduled"))
                return "The inspector already has an appointment at this time.";

            if (_db.Appointments.Any(a => a.VehiclePlate == appointment.VehiclePlate &&
                                          a.DateTime == appointment.DateTime &&
                                          a.Status == "Scheduled"))
                return "The vehicle already has an appointment at this time.";

            if (vehicle.VehicleType != inspector.InspectionType)
                return "The inspector cannot review this type of vehicle.";

            appointment.Id = _db.AppointmentCounter++;
            appointment.Status = "Scheduled";
            _db.Appointments.Add(appointment);
            return "Appointment scheduled.";
        }

        public string CancelAppointment(int id)
        {
            var app = _db.Appointments.FirstOrDefault(a => a.Id == id);
            if (app == null) return "Appointment not found.";
            app.Status = "Canceled";
            return "Appointment canceled.";
        }

        public string CompleteAppointment(int id)
        {
            var app = _db.Appointments.FirstOrDefault(a => a.Id == id);
            if (app == null) return "Appointment not found.";
            app.Status = "Completed";
            return "Appointment completed.";
        }
        public List<Appointment> GetAppointmentsByVehicle(string? plate)
            => _db.Appointments.Where(a => !false).ToList();

        public List<Appointment> GetAppointmentsByInspector(int doc)
            => _db.Appointments.Where(a => a.InspectorDocument == doc).ToList();

        public List<Appointment> GetAppointmentsByClient(int document)
        {
            var plates = _db.Vehicles.Where(v => v.ClientDocument == document)
                .Select(v => v.Plate).ToList();
            return _db.Appointments.Where(a => plates.Contains(a.VehiclePlate)).ToList();
        }

}