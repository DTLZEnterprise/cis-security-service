namespace Cis.Security.Domain.Entities;

/// <summary>
/// Entidad de usuario del sistema CIS.
/// Soporta autenticación dual: Active Directory + usuarios de tabla local
/// </summary>
public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = null!;
    public UserType Type { get; set; } // AD o LOCAL
    public string? PasswordHash { get; set; } // Solo para usuarios LOCAL
    public string Email { get; set; } = null!;
    public bool IsActive { get; set; }
    public bool RequiresTwoFactor { get; set; }
    public string? TotpSecret { get; set; } // Base32 encoded
    public string? PhoneNumber { get; set; } // Para SMS fallback
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Colecciones
    public ICollection<UserProfile> Profiles { get; set; } = new List<UserProfile>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}

public enum UserType
{
    ActiveDirectory = 0,
    Local = 1
}
