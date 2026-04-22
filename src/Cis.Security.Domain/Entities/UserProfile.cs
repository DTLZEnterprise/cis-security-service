namespace Cis.Security.Domain.Entities;

/// <summary>
/// Perfil de usuario multiempresa
/// Define acceso a: Empresa > Unidad de Negocio > Centro de Servicio
/// </summary>
public class UserProfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string CompanyId { get; set; } = null!; // Empresa (Hidrandina, Edelnor, etc.)
    public string? BusinessUnitId { get; set; } // Unidad de Negocio (opcional: si null, acceso a toda la empresa)
    public string? ServiceCenterId { get; set; } // Centro de Servicio (opcional)
    public Guid RoleId { get; set; } // Rol asignado
    public bool IsActive { get; set; }
    public DateTime AssignedAt { get; set; }
    public string? AssignedBy { get; set; } // Usuario administrador que hizo la asignación
    
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
