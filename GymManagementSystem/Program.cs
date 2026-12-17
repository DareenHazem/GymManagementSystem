using GymManagementSystem.Data;
using GymManagementSystem.DataSeeding;
using GymManagementSystem.Extensions;
using GymManagementSystem.Profiles;
using GymManagementSystem.Repository;
using GymManagementSystem.Repository.Contract;
using GymManagementSystem.Repositriy;
using GymManagementSystem.Repositriy.Contract;
using GymManagementSystem.Services;
using GymManagementSystem.Services.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IPlanRepository,PlanRepository >();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IPlanService,PlanServices>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddAutoMapper(mapper => mapper.AddProfile(profile: new MappingProfile()));
            #region AutoMapper
            // 2. Register multiple Mapping Profiles at once by passing multiple Profile objects to AddProfiles.
            //builder.Services.AddAutoMapper(mapper => mapper.AddProfiles([new MappingProfile(),..,..]));

            // In older versions (up to AutoMapper 14), we could pass the Assembly directly.
            // Starting from AutoMapper 15, a configuration action is required, so we pass an empty one.
            // AutoMapper then scans the specified Assembly and automatically discovers all classes inheriting from Profile.
            //builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);
            #endregion
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();

            var app = builder.Build();
            await app.MigrateAndSeedAsync(); //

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

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
