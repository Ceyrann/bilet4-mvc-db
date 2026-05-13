using Bilet4_Mvc.DAL;
using Microsoft.EntityFrameworkCore;

namespace Bilet4_Mvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<TeamDbContext>(options =>
            {
                options.UseSqlServer("Server=DESKTOP-GCUJ6KM;Database=TeamDb;Trusted_Connection=True;TrustServerCertificate=True");
            });
            var app = builder.Build();





            app.UseStaticFiles();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
