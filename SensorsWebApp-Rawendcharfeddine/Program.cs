using Microsoft.EntityFrameworkCore;
using SensorsWebApp_Rawendcharfeddine.Models;

namespace SensorsWebApp_Rawendcharfeddine
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<SensorsDbContext>(options =>
                   options.UseSqlServer(builder.Configuration
                  .GetConnectionString("SensorsDbConnection")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Stations}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
