using JobBoard.Application.Interfaces;
using JobBoard.Infrastructure.Persistence;
using JobBoard.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using JobBoard.Api.Filters;
using JobBoard.Application.Validators.JobVacancies;
using FluentValidation;
using JobBoard.Domain.Entities.Enums;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace JobBoard.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<ValidationFilter>();
        });
        builder.Services.AddValidatorsFromAssemblyContaining<CreateJobVacancyRequestValidator>();
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
        
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IJobVacancyService, JobVacancyService>();
        builder.Services.AddScoped<IResumeService, ResumeService>();
        builder.Services.AddScoped<IAiResumeParserService,AiResumeParserServiceResumeParserService>();                                                                                                                   
        builder.Services.AddAutoMapper(cfg => { }, typeof(MappingConfig));
        
        // use Ai 
        IConfigurationRoot config = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();
        string model = config["ModelName"]
                       ?? throw new InvalidOperationException("ModelName is missing from configuration / user secrets.");
        string? key = config["OpenAIKey"];
        builder.Services.AddChatClient(_ =>
                new OpenAIClient(
                        new ApiKeyCredential(key),
                        new OpenAIClientOptions
                        {
                            Endpoint = new Uri("https://generativelanguage.googleapis.com/v1beta/openai/")
                        })
                    .GetChatClient(model)
                    .AsIChatClient())
            .UseLogging();
        var jwtKey = builder.Configuration["Jwt:Key"]
                     ?? throw new InvalidOperationException("Jwt:Key is missing from appsettings.json.");

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };
            });
        // Add services to the container.
        builder.Services.AddAuthorization(options =>
        {
            foreach (var permission in Enum.GetNames<Permissions>())
            {
                options.AddPolicy(permission, policy =>
                    policy.RequireClaim("permission", permission));
            }
        });

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();
        
        await DbInitializer.SeedAsync(app.Services);
        
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}