using System.ComponentModel.DataAnnotations;

namespace FiapCloudGames.Application.DTOs;

public class CreateGameRequestDTO()
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Required]
    public DateTime LaunchAt { get; set; }

    [Range(0, 18)]
    public int MinAge { get; set; }
}
