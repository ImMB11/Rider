using Moq;
using NUnit.Framework;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.ParcoursUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;
using UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;

namespace UniversiteDomainUnitTests;

public class ParcoursUnitTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public async Task CreateParcoursUseCase()
    {
        long idParcours = 1;
        String nomParcours = "Ue 1";
        int anneFormation = 2;

        Parcours parcoursAvant = new Parcours
        {
            NomParcours = nomParcours,
            AnneeFormation = anneFormation
        };

        var mockParcours = new Mock<IParcoursRepository>();

        mockParcours
            .Setup(repo => repo.FindByConditionAsync(p => p.Id.Equals(idParcours)))
            .ReturnsAsync((List<Parcours>)null);

        Parcours parcoursFinal = new Parcours
        {
            Id = idParcours,
            NomParcours = nomParcours,
            AnneeFormation = anneFormation
        };

        mockParcours
            .Setup(repo => repo.CreateAsync(parcoursAvant))
            .ReturnsAsync(parcoursFinal);

        var mockFactory = new Mock<IRepositoryFactory>();

        mockFactory.Setup(facto => facto.ParcoursRepository())
            .Returns(mockParcours.Object);

        CreateParcoursUseCase useCase =
            new CreateParcoursUseCase(mockFactory.Object);

        var parcoursTeste = await useCase.ExecuteAsync(parcoursAvant);

        Assert.That(parcoursTeste.Id, Is.EqualTo(parcoursFinal.Id));
        Assert.That(parcoursTeste.NomParcours, Is.EqualTo(parcoursFinal.NomParcours));
        Assert.That(parcoursTeste.AnneeFormation, Is.EqualTo(parcoursFinal.AnneeFormation));
    }

    [Test]
    public async Task AddEtudiantDansParcoursUseCase()
    {
        long idEtudiant = 1;
        long idParcours = 3;

        Etudiant etudiant = new Etudiant
        {
            Id = 1,
            NumEtud = "1",
            Nom = "nom1",
            Prenom = "prenom1",
            Email = "1"
        };

        Parcours parcours = new Parcours
        {
            Id = 3,
            NomParcours = "Ue 3",
            AnneeFormation = 1
        };

        var mockEtudiant = new Mock<IEtudiantRepository>();
        var mockParcours = new Mock<IParcoursRepository>();

        List<Etudiant> etudiants = new List<Etudiant>();
        etudiants.Add(new Etudiant { Id = 1 });

        mockEtudiant
            .Setup(repo => repo.FindByConditionAsync(e => e.Id.Equals(idEtudiant)))
            .ReturnsAsync(etudiants);

        List<Parcours> parcourses = new List<Parcours>();
        parcourses.Add(parcours);

        List<Parcours> parcoursFinaux = new List<Parcours>();

        Parcours parcoursFinal = new Parcours
        {
            Id = 3,
            NomParcours = "Ue 3",
            AnneeFormation = 1
        };

        parcoursFinal.Inscrits.Add(etudiant);
        parcoursFinaux.Add(parcoursFinal);

        mockParcours
            .Setup(repo => repo.FindByConditionAsync(e => e.Id.Equals(idParcours)))
            .ReturnsAsync(parcourses);

        mockParcours
            .Setup(repo => repo.AddEtudiantAsync(idParcours, idEtudiant))
            .ReturnsAsync(parcoursFinal);

        var mockFactory = new Mock<IRepositoryFactory>();

        mockFactory.Setup(facto => facto.EtudiantRepository())
            .Returns(mockEtudiant.Object);

        mockFactory.Setup(facto => facto.ParcoursRepository())
            .Returns(mockParcours.Object);

        AddEtudiantDansParcoursUseCase useCase =
            new AddEtudiantDansParcoursUseCase(mockFactory.Object);

        var parcoursTest = await useCase.ExecuteAsync(idParcours, idEtudiant);

        Assert.That(parcoursTest.Id, Is.EqualTo(parcoursFinal.Id));
        Assert.That(parcoursTest.Inscrits, Is.Not.Null);
        Assert.That(parcoursTest.Inscrits.Count, Is.EqualTo(1));
        Assert.That(parcoursTest.Inscrits[0].Id, Is.EqualTo(idEtudiant));
    }

    [Test]
    public async Task AddUeDansParcoursUseCase()
    {
        long idUe = 1;
        long idParcours = 3;

        Ue ue = new Ue
        {
            Id = idUe,
            NumeroUe = "UE01",
            Intitule = "Architecture des SI"
        };

        Parcours parcours = new Parcours
        {
            Id = idParcours,
            NomParcours = "ASIW",
            AnneeFormation = 1
        };

        var mockUe = new Mock<IUeRepository>();
        var mockParcours = new Mock<IParcoursRepository>();

        List<Ue> ues = new List<Ue>();
        ues.Add(ue);

        mockUe
            .Setup(repo => repo.FindByConditionAsync(e => e.Id.Equals(idUe)))
            .ReturnsAsync(ues);

        List<Parcours> parcourses = new List<Parcours>();
        parcourses.Add(parcours);

        Parcours parcoursFinal = new Parcours
        {
            Id = idParcours,
            NomParcours = "ASIW",
            AnneeFormation = 1
        };

        parcoursFinal.UesEnseignees.Add(ue);

        mockParcours
            .Setup(repo => repo.FindByConditionAsync(p => p.Id.Equals(idParcours)))
            .ReturnsAsync(parcourses);

        mockParcours
            .Setup(repo => repo.AddUeAsync(idParcours, idUe))
            .ReturnsAsync(parcoursFinal);

        var mockFactory = new Mock<IRepositoryFactory>();

        mockFactory.Setup(facto => facto.UeRepository())
            .Returns(mockUe.Object);

        mockFactory.Setup(facto => facto.ParcoursRepository())
            .Returns(mockParcours.Object);

        AddUeDansParcoursUseCase useCase =
            new AddUeDansParcoursUseCase(mockFactory.Object);

        var parcoursTest = await useCase.ExecuteAsync(idParcours, idUe);

        Assert.That(parcoursTest.Id, Is.EqualTo(parcoursFinal.Id));
        Assert.That(parcoursTest.UesEnseignees, Is.Not.Null);
        Assert.That(parcoursTest.UesEnseignees.Count, Is.EqualTo(1));
        Assert.That(parcoursTest.UesEnseignees[0].Id, Is.EqualTo(idUe));
    }
}