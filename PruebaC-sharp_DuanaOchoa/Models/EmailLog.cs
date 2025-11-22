namespace PruebaC_sharp_DuanaOchoa.Models;

public class EmailLog
{
    public int Id { get; set; }
    public string To { get; set; }
    public string Subject { get; set; }
    public string Message { get; set; }
    public string Status { get; set; } // sent / not sent
    public DateTime Date { get; set; }
}