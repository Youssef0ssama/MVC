using ITIEntities;
using ITIEntities.Repo;
using System.Linq;

namespace ITI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
            builder.Services.AddAuthentication("CookieAuth")
                .AddCookie("CookieAuth", options =>
                {
                    options.LoginPath = "/Account/Login";
                });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            try
            {
                var roleRepo = new RoleRepo();
                var userRepo = new UserRepo();
                if (!roleRepo.GetAll().Any(r => r.Name == "Admin"))
                {
                    roleRepo.Add(new Role { Name = "Admin" });
                }
                if (!userRepo.FindAll(u => u.UserName == "admin").Any())
                {
                    var adminRole = roleRepo.FindAll(r => r.Name == "Admin").FirstOrDefault();
                    if (adminRole != null)
                    {
                        userRepo.Add(new User { UserName = "admin", PasswordHash = "admin", RoleId = adminRole.Id });
                    }
                }
            }
            catch
            {

            }

            app.Run();
        }
    }
}
