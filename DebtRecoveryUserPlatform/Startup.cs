using DebtRecoveryUserPlatform.Data;
using DebtRecoveryUserPlatform.Models;
using DebtRecoveryUserPlatform.Models.Interfaces;
using DebtRecoveryUserPlatform.Models.Role;
using DebtRecoveryUserPlatform.Models.Systems;
using DebtRecoveryUserPlatform.Repositories.Class;
using DebtRecoveryUserPlatform.Services;
using LeadsModuleAPI.Repository.Interface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;

namespace DebtRecoveryUserPlatform
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }
        readonly string MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();

            services.AddScoped<ITokenService, TokenService>();
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["TokenKey"])),
                        ValidateIssuer = false,
                        ValidateAudience = false
                    };
                });

            services.AddCors(options =>
            {
                options.AddPolicy(MyAllowSpecificOrigins,
                    builder =>
                    {
                        builder
                        .WithOrigins("http://localhost:97", "http://localhost:98", "http://localhost:99", "http://192.168.88.134:97", "http://192.168.88.134:98", "http://192.168.88.134:99", "http://192.168.88.134:114", "http://192.168.88.134:116", "http://192.168.88.134:8080", "http://192.168.88.134:8081", "http://192.168.88.134:44330", "http://192.168.88.134:44341", "http://localhost:8080", "http://localhost:8081", "http://localhost:44330", "http://localhost:44341", "http://192.168.88.90:8080", "http://192.168.88.135:8080", "http://192.168.88.135:44330", "http://192.168.88.135:44341", "https://localhost:97", "https://localhost:98", "https://localhost:99", "https://192.168.88.134:97", "https://192.168.88.134:98", "https://192.168.88.134:99", "https://192.168.88.134:114", "https://192.168.88.134:116", "https://192.168.88.134:8080", "https://192.168.88.134:8081", "https://192.168.88.134:44330", "https://192.168.88.134:44341", "https://localhost:8080", "https://localhost:8081", "https://localhost:44330", "https://localhost:44341", "https://192.168.88.90:8080", "https://192.168.88.135:8080", "https://192.168.88.135:44330", "https://192.168.88.135:44341")
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                    });
            });

            services.AddIdentity<UserAdministration, Role>()
            .AddEntityFrameworkStores<DBContext>();
            services.AddDbContext<DBContext>(options => options.UseSqlServer(Configuration.GetConnectionString("UserDatabase")));
            services.AddScoped<RepositoryInterface<Systems>, RSystems>();

            services.AddTransient<RepositoryInterface<Systems>, RSystems>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseCors(MyAllowSpecificOrigins);

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Get}");
            });
        }
    }
}
