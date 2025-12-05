using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Repositories;
using Repositories.Abstarct;
using Repositories.Concrete;
using Services;
using Services.Concrete;
using StoreApp.InfraStructure.Extensions;
using StoreApp.Models;

namespace StoreApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers(); // WEB API baðlantýsý için

            // Add services to the container.   // IOC // 
            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();

            builder.Services.ConfigureDbContex(builder.Configuration); // Extensions
            builder.Services.ConfigureIdentity();
            builder.Services.ConfigureRepositoryRegistration(); // Extensions
            builder.Services.ConfigureServiceRegistration();   // Extensions
            builder.Services.ConfigureRouting(); // Extensions
            builder.Services.ConfigureSession(); // Extensions
            builder.Services.ConfigureApplicationCookine(); // Extensions




            builder.Services.AddAutoMapper(typeof(Program));

            

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.Cookie.Name = "StoreApp.Session";
                options.IdleTimeout = TimeSpan.FromMinutes(10);
            });

            


            var app = builder.Build();   
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }


            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseSession();
            app.ConfigureAndCheckMigrations(); // Auto Migrations
            app.UseRequestLocalization(); //Localization methods
            app.ConfigureDefauldAdminUser(); // default kullanýcý oluþturmak için oluþturulan configuration

            app.UseRouting();
            app.UseAuthentication(); // oturm açma  1. 
            app.UseAuthorization();  // yrtkilrndirme 2. 

            app.UseEndpoints(endpoints =>
            {
                // Admin Area route
                endpoints.MapAreaControllerRoute(
                    name: "Admin",
                    areaName: "Admin",
                    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}");


                // Default route
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapRazorPages();

                endpoints.MapControllers(); // WEB API baðlantý iþlemi
            });






            app.Run();
        }
    }
}
