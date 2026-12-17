using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using WebLabsV06.DAL.Data;
using WebLabsV06.DAL.Entities;
namespace WebLabsV06.Services;

public class DummyEmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage) => Task.CompletedTask;
}

public static class DbInitializer
{
    public static async Task Seed(ApplicationDbContext context,
        UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // применить миграции (создать БД, если её нет)
        context.Database.Migrate();

        if (!context.Roles.Any())
            await roleManager.CreateAsync(new IdentityRole("admin"));

        if (!context.Users.Any())
        {
            var user = new ApplicationUser { Email = "user@mail.ru", UserName = "user@mail.ru" };
            await userManager.CreateAsync(user, "123456");

            var admin = new ApplicationUser { Email = "admin@mail.ru", UserName = "admin@mail.ru" };
            await userManager.CreateAsync(admin, "123456");
            await userManager.AddToRoleAsync(admin, "admin");
        }
    }
}
