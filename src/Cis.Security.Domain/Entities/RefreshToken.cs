namespace Cis.Security.Domain.Entities;

/// <summary>
/// Refresh Token para renovación de Access Tokens
/// Implementa rotación de tokens: al renovar, se invalida el token anterior
/// </summary>
public class RefreshToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Token { get; set; } = null!;
    public DateTime IssuedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    
    public User User { get; set; } = null!;
}
