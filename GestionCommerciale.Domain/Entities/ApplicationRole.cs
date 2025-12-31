using Microsoft.AspNetCore.Identity;

namespace GestionCommerciale.Domain.Entities;

public class ApplicationRole : IdentityRole
{
    public string Description { get; set; } = string.Empty;
}
