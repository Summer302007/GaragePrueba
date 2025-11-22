using PruebaC_sharp_DuanaOchoa.Data;
using PruebaC_sharp_DuanaOchoa.Models;

namespace PruebaC_sharp_DuanaOchoa.Services;

public class EmailService
{
    private readonly Database _db;
    public EmailService(Database db) { _db = db; }

    public void SendEmail(string to, string subject, string message)
    {
        try
        {
            Console.WriteLine($"Email sent to: {to}");
            Console.WriteLine("Subject: " + subject);
            Console.WriteLine("Message: " + message);
            Console.WriteLine("-------------------");

            _db.EmailLogs.Add(new EmailLog
            {
                Id = _db.EmailLogs.Count + 1,
                To = to,
                Subject = subject,
                Message = message,
                Status = "sent",
                Date = DateTime.Now
            });
        }
        catch
        {
            _db.EmailLogs.Add(new EmailLog
            {
                Id = _db.EmailLogs.Count + 1,
                To = to,
                Subject = subject,
                Message = message,
                Status = "not sent",
                Date = DateTime.Now
            });
        }
    }
}
