namespace Cis.Security.Domain.Entities;

/// <summary>
/// Rol del sistema con jerarquía definida
/// Roles por orden de privilegio: SUPER_ADMIN > ADMIN_EMPRESA > ADMIN_SEGURIDAD > ... > CRM_CONSULTA
/// </summary>
public class Role
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!; // SUPER_ADMIN, ADMIN_EMPRESA, ADMIN_SEGURIDAD, SUPERVISOR_CRM, AGENTE_CRM, CRM_CONSULTA, AUDITOR, INTEGRADOR_API
    public string Description { get; set; } = null!;
    public int Hierarchy { get; set; } // Mayor número = mayor privilegio
    public bool IsSystem { get; set; } // Si es true, no se puede borrar
    public bool RequiresTwoFactor { get; set; }
    public int AccessTokenMinutes { get; set; } = 15; // Por defecto 15 minutos
    public int RefreshTokenHours { get; set; } = 8; // Por defecto 8 horas
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public ICollection<Permission> Permissions { get; set; } = new List<Permission>();
    public ICollection<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();
}
