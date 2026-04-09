namespace LAB06Tuto.Models;

public class Reservation
{
    public int id { get; set; }
    public int roomId { get; set; }
    public string organizerName { get; set; }
    public string topic { get; set; }
    public DateOnly date { get; set; }
    public TimeOnly startTime { get; set; }
    public TimeOnly endTime { get; set; }
    public string status { get; set; }
}