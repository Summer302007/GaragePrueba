using PruebaC_sharp_DuanaOchoa.Data;
using PruebaC_sharp_DuanaOchoa.Services;
using PruebaC_sharp_DuanaOchoa.Menus;

var db = new Database();

var clientService = new ClientService(db);
var vehicleService = new VehicleService(db);
var inspectorService = new InspectorService(db);
var appointmentService = new AppointmentService(db);
var emailService = new EmailService(db);

// Llamar al menú principal
MainMenu.Show(clientService, vehicleService, inspectorService, appointmentService, emailService);