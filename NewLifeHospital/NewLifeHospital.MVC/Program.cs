using Microsoft.EntityFrameworkCore;
using NewLifeHospital.DAL.Data;
using NewLifeHospital.DAL.Repository;

namespace NewLifeHospital.MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //register DbContext
            builder.Services.AddDbContext<PatientInfoDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            // DI for Repo

            builder.Services.AddScoped<IRepository,RepositoryImpl>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=PatientInfo}/{action=RegisterForMembership}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
