using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GestionCommerciale.Infrastructure.Data;
using GestionCommerciale.Domain.Entities;
using System.Security.Claims;
using GestionCommerciale.Application.Constants;

namespace GestionCommerciale.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
    {
        // Migrate database
        await context.Database.MigrateAsync();

        // Seed Roles and Permissions
        var roleNames = new[] { "SuperAdmin", "Admin", "User" };
        foreach (var roleName in roleNames)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new ApplicationRole { Name = roleName };
                await roleManager.CreateAsync(role);
            }

            // Assign Permissions
            if (roleName == "SuperAdmin")
            {
                await AssignPermissionsToRole(roleManager, role, Permissions.AllPermissions);
            }
            else if (roleName == "Admin")
            {
                var adminPermissions = Permissions.AllPermissions.Where(p => p != Permissions.UsersManage).ToList();
                await AssignPermissionsToRole(roleManager, role, adminPermissions);
            }
            else if (roleName == "User")
            {
                var userPermissions = new List<string> { Permissions.ProductsRead, Permissions.SalesRead };
                await AssignPermissionsToRole(roleManager, role, userPermissions);
            }
        }

        // Seed SuperAdmin User
        var adminEmail = "superadmin@system.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                FullName = "Super Administrator",
                UserName = "superadmin",
                Email = adminEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
            }
        }

        // Seed Categories, Products, etc. (Existing logic)
        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new Category { Name = "Informatique" },
                new Category { Name = "Bureautique" }
            };
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        if (!await context.Products.AnyAsync())
        {
            var category = await context.Categories.FirstAsync();
            await context.Products.AddAsync(new Product 
            { 
                Name = "Laptop Dell XPS", 
                Code = "LPT001", 
                PurchasePrice = 800, 
                SalePrice = 1200, 
                Quantity = 10, 
                CategoryId = category.Id 
            });
            await context.SaveChangesAsync();
        }
    }

    private static async Task AssignPermissionsToRole(RoleManager<ApplicationRole> roleManager, ApplicationRole role, List<string> permissions)
    {
        var currentClaims = await roleManager.GetClaimsAsync(role);
        foreach (var permission in permissions)
        {
            if (!currentClaims.Any(c => c.Type == "Permission" && c.Value == permission))
            {
                await roleManager.AddClaimAsync(role, new Claim("Permission", permission));
            }
        }
    }
}
