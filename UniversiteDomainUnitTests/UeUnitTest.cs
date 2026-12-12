using System.Linq.Expressions;
using Moq;
using NUnit.Framework;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.UeUseCases.Create;

namespace UniversiteDomainUnitTests;

public class UeUnitTest
{
    [Test]
    public async Task CreateUeUseCase()
    {
        long idUe = 1;
        string numeroUe = "UE01";
        string intitule = "Architecture des SI";

        Ue ueAvant = new Ue
        {
            NumeroUe = numeroUe,
            Intitule = intitule
        };

        // Simulation du repository
        var mockUe = new Mock<IUeRepository>();

        mockUe
            .Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue>());

        Ue ueFinale = new Ue
        {
            Id = idUe,
            NumeroUe = numeroUe,
            Intitule = intitule
        };

        mockUe.Setup(repo => repo.CreateAsync(ueAvant))
            .ReturnsAsync(ueFinale);

        // Simulation de la factory
        var mockFactory = new Mock<IRepositoryFactory>();

        mockFactory.Setup(facto => facto.UeRepository())
            .Returns(mockUe.Object);

        mockFactory.Setup(facto => facto.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Création du use case
        CreateUeUseCase useCase =
            new CreateUeUseCase(mockFactory.Object);

        var ueTestee = await useCase.ExecuteAsync(ueAvant);

        // Vérification du résultat
        Assert.That(ueTestee.Id, Is.EqualTo(ueFinale.Id));
        Assert.That(ueTestee.NumeroUe, Is.EqualTo(ueFinale.NumeroUe));
        Assert.That(ueTestee.Intitule, Is.EqualTo(ueFinale.Intitule));
    }
}