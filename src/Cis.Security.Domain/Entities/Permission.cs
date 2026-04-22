namespace Cis.Security.Domain.Entities;

/// <summary>
/// Permiso granular del sistema
/// Ejemplos: CRM.CONSULTA, CRM.EXPORTAR, ADMIN.GESTIONAR_USUARIOS, AUDITAR.VER_LOGS
/// </summary>
public class Permission
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!; // Ej: "CRM.CONSULTA", "CRM.EXPORTAR"
    public string Description { get; set; } = null!;
    public string Module { get; set; } = null!; // Ej: "CRM", "ADMIN", "AUDITORIA"
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public ICollection<Role> Roles { get; set; } = new List<Role>();
}
