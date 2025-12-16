using Microsoft.EntityFrameworkCore;
using mvc.Repository;
// dotnet add package Microsoft.EntityFrameworkCore !!! встановлюємо пакети, інакше код не працюватиме, View > Terminal (або NuGet)
// dotnet add package Microsoft.EntityFrameworkCore.SqlServer !!!

namespace mvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // отримуємо рядок підключення з конфігураційного файлу appsettings.json (ідемо туди і дивимося)
            string? connection = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<StudentContext>(options => options.UseSqlServer(connection));
            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<IRepository, StudentRepository>(); // !!!

            var app = builder.Build();
            app.UseStaticFiles();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Student}/{action=Index}/{id?}"); 

            app.Run();
        }
    }
}