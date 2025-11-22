# PruebaC-sharp-DuanaOchoa

## Author Information
- **Name:** Duana Ochoa
- **Email:** duanaochoa05@gmail.com
- **Document ID:** 1043444837

## Project Description
This console application in C# manages technical-mechanics appointments for the "Ruedas Felices" center.  
It handles clients, vehicles, inspectors, and appointments, ensuring data integrity, avoiding duplicate bookings, and automating scheduling.

The system uses **Object-Oriented Programming (OOP)** principles and includes proper error handling and validations.

---

## Repository
You can find the complete project repository here:  
[GaragePrueba GitHub Repository](https://github.com/Summer302007/GaragePrueba.git)

---

## Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download)
- Visual Studio Code, Rider, or any C# compatible IDE

---

## Project Structure
```
PruebaC-sharp-DuanaOchoa/
│
├── Data/
│ └── Database.cs
├── Menus/
│ ├── AppointmentMenu.cs
│ ├── ClientMenu.cs
│ ├── InspectorMenu.cs
│ ├── MainMenu.cs
│ └── VehicleMenu.cs
├── Models/
│ ├── Client.cs
│ ├── EmailLog.cs
│ ├── Inspector.cs
│ ├── Vehicle.cs
│ └── Appointment.cs
├── Services/
│ ├── ClientService.cs
│ ├── VehicleService.cs
│ ├── InspectorService.cs
│ ├── AppointmentService.cs
│ └── EmailService.cs
├── classDiagram.mmd
├── Program.cs
└── README.md
```

---

## How to Run
1. Clone the repository:
```bash
git clone https://github.com/Summer302007/GaragePrueba.git
```
2. Open the project folder in your IDE.

3. Build the project:  
```bash
dotnet build
```
4. Run the project:
 ```bash
dotnet run
```
5. The main menu will appear. Navigate using the numeric options:
- `1` → Clients  
- `2` → Vehicles  
- `3` → Inspectors  
- `4` → Appointments  
- `0` → Exit

---

## Features

**Clients**
- Add, edit, list clients
- Validate unique document ID

**Vehicles**
- Add, edit, list vehicles by client
- Validate unique plate

**Inspectors**
- Add, edit, list inspectors
- Filter by inspection type
- Validate unique document ID

**Appointments**
- Schedule, cancel, complete appointments
- List appointments by client, vehicle, inspector
- Simulate sending email confirmation
- Keep a history of emails with status (sent/not sent)

---

## Error Handling
- All inputs are validated
- Clear error messages are displayed
- `try-catch` blocks are used
- Business rules are enforced (unique IDs, no double booking, type compatibility)

---

## How to View Diagrams with Mermaid

### In JetBrains IDE (Rider, IntelliJ)
1. Install the **Mermaid plugin** from the Marketplace:  
   - Open settings (`Ctrl+Alt+S` or `Cmd+Alt+S` on macOS)  
   - Go to **Plugins → Marketplace**  
   - Search for `"Mermaid"` and click **Install**  
   - Restart the IDE
   - The diagram will render automatically in real time in the preview.




