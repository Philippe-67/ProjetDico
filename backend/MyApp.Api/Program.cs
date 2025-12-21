using MyApp.Api.Interfaces;
using MyApp.Api.Repositories;
using MyApp.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace MyApp.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                var builder = WebApplication.CreateBuilder(args);

            // On ajoute les services nécessaires pour les contrôleurs (API standard)
            builder.Services.AddControllers();

            // Enregistrement des dépendances avec les bonnes interfaces
            builder.Services.AddSingleton<IWordRepository, WordRepository>();
            builder.Services.AddScoped<IWordService, WordService>();
            builder.Services.AddSingleton<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Ajout de la configuration CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    // Accepte les origines de développement et de conteneur
                    policy.WithOrigins(
                        "http://localhost:5173",    // Dev Vite
                        "http://localhost",         // Docker frontend (port 80)
                        "http://localhost:8080"       // Docker frontend explicite
                    )
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "JwtBearer";
                options.DefaultChallengeScheme = "JwtBearer";
            })
            .AddJwtBearer("JwtBearer", options =>
            {
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "ProjetDico",
                    ValidAudience = "ProjetDico",
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes("IamA32ByteSuperSecretKeyForJWT!!123")) // 32 caractères ASCII
                };
            });

            var app = builder.Build();

            // Endpoint de santé pour les healthchecks Docker (accessible sans authentification)
            app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
                .WithName("Health")
                .AllowAnonymous();

            // On configure le pipeline HTTP
            // Swagger activé en développement ET en production (pour tests dans Docker)
            if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Utilisation de la politique CORS (doit être avant UseHttpsRedirection)
            app.UseCors("AllowFrontend");
            
            // HTTPS redirection seulement en développement
            if (!app.Environment.IsProduction())
            {
                app.UseHttpsRedirection();
            }
            
            app.UseAuthentication();
            app.UseAuthorization();

            // On indique à l'application d'utiliser les contrôleurs
            app.MapControllers();

            app.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur fatale au démarrage: {ex}");
                throw;
            }
        }
    }
}
