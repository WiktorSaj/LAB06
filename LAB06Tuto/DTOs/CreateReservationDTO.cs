using System.ComponentModel.DataAnnotations;

namespace LAB06Tuto.DTOs;

public class CreateReservationDTO
{
    public int roomId { get; set; }
    [Required]
    public string organizerName { get; set; }
    [Required]
    public string topic { get; set; }
    public DateOnly date { get; set; }
    public TimeOnly startTime { get; set; }
    public TimeOnly endTime { get; set; }
    public string status { get; set; }
}