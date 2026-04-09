using System.ComponentModel.DataAnnotations;

namespace LAB06Tuto.DTOs;

public class CreateRoomDTO
{
    [StringLength(100)]
    public string name { get; set; }
}