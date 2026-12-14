using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.JeuxDeDonnees;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.RepositoryFactories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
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

// Configuration du contexte de la base de données
builder.Services.AddDbContext<UniversiteDbContext>(
    options => options.UseMySQL(connectionString));

// Injection de la factory
builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();

// Création des services
var app = builder.Build();

// Configuration du serveur Web
app.UseHttpsRedirection();
app.MapControllers();

// Configuration de Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Initisation de la base de données
ILogger logger = app.Services.GetRequiredService<ILogger<BdBuilder>>();
logger.LogInformation("Chargement des données de test");

using (var scope = app.Services.CreateScope())
{
    UniversiteDbContext context = scope.ServiceProvider
        .GetRequiredService<UniversiteDbContext>();

    IRepositoryFactory repositoryFactory = scope.ServiceProvider
        .GetRequiredService<IRepositoryFactory>();

    // C'est ici que vous changez le jeu de données
    // pour démarrer sur une base vide par exemple
    BdBuilder seedBD = new BasicBdBuilder(repositoryFactory);
    await seedBD.BuildUniversiteBdAsync();
}

// Exécution de l'application
app.Run();