using BLL.Mapper;
using BLL.Service.Abstraction;
using BLL.Service.Impelementation;
using DAL.Database;
using DAL.Repo.Abstraction;
using DAL.Repo.Impelementation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NLog;
using NLog.Web;
using System.Text;
using Task_Management.Filters;

namespace Task_Management
{
    public class Program
    {
        public static void Main(string[] args)

        {

            var logger = LogManager
               .Setup()
               .LoadConfigurationFromFile("nlog.config")
               .GetCurrentClassLogger();
            try
            {


                var builder = WebApplication.CreateBuilder(args);
                builder.Logging.ClearProviders();
                builder.Host.UseNLog();
                // Add services to the container.



                builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
                 ));

                builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
                builder.Services.AddScoped<ITaskRepository, TaskRepository>();
                builder.Services.AddAutoMapper(typeof(MappingProfile));

                builder.Services.AddScoped<IProjectService, ProjectService>();
                builder.Services.AddScoped<ITaskService, TaskService>();

                builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                }).AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                    };
                });

                builder.Services.AddAuthorization();

                builder.Services.AddControllers(options =>
                    {
                    options.Filters.Add<ValidateModelAttribute>();
                    });

                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("AllowAngularApp", policy =>
                    {
                        policy
                            .WithOrigins("http://localhost:4200")
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
                });



                // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen();

                var app = builder.Build();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }
                app.UseHttpsRedirection();

                app.UseCors("AllowAngularApp");
                app.UseMiddleware<ExceptionMiddleware>();
                app.UseAuthentication();
                app.UseAuthorization();
                app.MapControllers();

                app.Run();
            }
            catch (Exception ex)
            {

                logger.Error(ex, "Application stopped due to an exception");
                throw;
            }
            finally
            {
                LogManager.Shutdown();
              }
            }

    }
}
