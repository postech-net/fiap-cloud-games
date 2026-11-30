namespace FiapCloudGames.Application.DTOs.Auth;

public record TokenResponse
{
    public string Token { get; set; } = string.Empty;
    public string TokenType { get; set; } = string.Empty;
    public DateTime Expiration { get; set; } 
}