using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.RepositoryFactories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Mis en place d'un annuaire des services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddLogging(options =>
{
    options.ClearProviders();
    options.AddConsole();
});

// Configuration de la connexion à MySql
String connectionString = builder.Configuration
    .GetConnectionString("MySqlConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'MySqlConnection' not found.");

// Création du contexte de la base de données
builder.Services.AddDbContext<UniversiteDbContext>(
    options => options.UseMySQL(connectionString));

// La factory est rajoutée dans les services de l'application
builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();

// Création de tous les services qui sont stockés dans app
var app = builder.Build();

// Configuration du serveur Web
app.UseHttpsRedirection();
app.MapControllers();

// Configuration de Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Initialisation de la base de données
// A commenter si vous ne voulez pas vider la base à chaque Run!
using (var scope = app.Services.CreateScope())
{
    // On récupère le logger
    var logger = scope.ServiceProvider
        .GetRequiredService<ILogger<UniversiteDbContext>>();

    // On récupère le contexte de la base de données
    DbContext context = scope.ServiceProvider
        .GetRequiredService<UniversiteDbContext>();

    logger.LogInformation("Initialisation de la base de données");

    // Suppression de la BD
    logger.LogInformation("Suppression de la BD si elle existe");
    await context.Database.EnsureDeletedAsync();

    // Recréation des tables vides
    logger.LogInformation("Création de la BD et des tables à partir des entities");
    await context.Database.EnsureCreatedAsync();
}

// Exécution de l'application
app.Run();