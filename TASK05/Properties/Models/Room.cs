using System.ComponentModel.DataAnnotations;

public class Room
{
    public int Id { get; set; }

    [Required] 
    [MinLength(1)] 
    public string Name { get; set; } = string.Empty;

    [Required]
    [MinLength(1)] 
    public string BuildingCode { get; set; } = string.Empty;

    public int Floor { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Positive Integer it must be")]
    public int Capacity { get; set; }

    public bool HasProjector { get; set; }

    public bool IsActive { get; set; }
}