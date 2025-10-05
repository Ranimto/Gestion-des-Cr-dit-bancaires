// Crée un constructeur d’application web, args contient les arguments passés au programme (
using FluentValidation;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using FluentValidation;
using FluentValidation.AspNetCore;
using Infrastructure.Persistance;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Application.Common.Interfaces;
using Infrastructure.Identity;
using Infrastructure.Seed;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container. Ajoute le support des contrôleurs dans le conteneur d’injection de dépendances (DI).
// Sans ça, tes endpoints en mode MVC/API ne fonctionneront pas.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Ajout de MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Application.AssemblyReference).Assembly));

// Ajout FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(typeof(Application.AssemblyReference).Assembly);

// Ajout Identity
builder.Services.AddIdentity<UtilisateurIdentity, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;

}).AddEntityFrameworkStores<DbContextApplication>().AddDefaultTokenProviders();

// Ajout des services personnalisés
builder.Services.AddScoped<JwtService>(); // ou AddSingleton selon ton besoin
builder.Services.AddScoped<IIdentityService, IdentityService>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

//Construit l’application avec toutes les configurations et services ajoutés.
var app = builder.Build();
//  Seed des rôles et admin par défaut
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UtilisateurIdentity>>();

    await RoleSeeder.SeedRolesAsync(roleManager);
    await RoleSeeder.SeedAdminUserAsync(userManager, roleManager);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//Force la redirection des requêtes HTTP vers HTTPS (plus sécurisé).
app.UseHttpsRedirection();


//Ça ne sert que si tu as configuré l’authentification et ajouté [Authorize] sur tes contrôleurs ou actions.
app.UseAuthorization();


//Mappe toutes les routes définies dans tes contrôleurs vers le pipeline HTTP.
app.MapControllers();

//Lance l’application et commence à écouter les requêtes HTTP.
app.Run();
