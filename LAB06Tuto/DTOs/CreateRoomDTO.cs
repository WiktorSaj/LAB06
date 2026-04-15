using System.ComponentModel.DataAnnotations;

namespace LAB06Tuto.DTOs;

public class CreateRoomDTO
{
    [Required]
    [StringLength(100)]
    public string name { get; set; }
    [Required]
    public string buildingCode { get; set; }
    public int floor { get; set; }
    [Range(1, 250)]
    public int capacity { get; set; }
    public bool hasProjector { get; set; }
    public bool isActive { get; set; }
}