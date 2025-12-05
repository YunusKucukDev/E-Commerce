using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repositories;
using System.Threading.Tasks;

namespace StoreApp.InfraStructure.Extensions
{
    public static class ApplicationExtension
    {
        public static async void ConfigureAndCheckMigrations(this IApplicationBuilder app)       // Migration Ekledikten sonra databsei ıtımatik update etmesi için kullanılan configuration
        {
            RepositoryContex contex = app
                .ApplicationServices
                .CreateScope()
                .ServiceProvider
                .GetRequiredService<RepositoryContex>();

            if (contex.Database.GetPendingMigrations().Any())
            {
                contex.Database.Migrate();                

            }
        }

        public static void ConfigureLocalization(this WebApplication app)
        {
            app.UseRequestLocalization(options =>
            {
                options.AddSupportedCultures("tr-Tr")
                .AddSupportedUICultures("tr-TR")
                .SetDefaultCulture("tr-Tr");
            });
        }

        public static async Task ConfigureDefauldAdminUser(this IApplicationBuilder app)
        {
            const string adminUser = "Admin";
            const string adminPassword = "Admin+123456";

            // UserManager


            UserManager<IdentityUser> userManager = app
                .ApplicationServices
                .CreateScope()
                .ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();


            // RoleManager

            RoleManager<IdentityRole> roleManager = app
                .ApplicationServices
                .CreateAsyncScope()
                .ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            IdentityUser user = await userManager.FindByNameAsync(adminUser);
            if (user is null)
            {
                user = new IdentityUser(adminUser)
                {
                    Email = "admin123@gmail.com",
                    PhoneNumber = "5768768768",
                    UserName = adminUser,

                };

                var result = await userManager.CreateAsync(user, adminPassword);
                if (!result.Succeeded)
                {
                    throw new Exception("Admin User could not created");
                }

                var roleResult = await userManager.AddToRolesAsync(user,
                   roleManager
                   .Roles
                   .Select(r => r.Name)
                   .ToList()
                );

                if (!roleResult.Succeeded)
                {
                    throw new Exception("System Have problems with role definition");
                }
            }
        }


    }
}
