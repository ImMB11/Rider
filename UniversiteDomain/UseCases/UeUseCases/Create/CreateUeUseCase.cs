using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.UeExceptions;

namespace UniversiteDomain.UseCases.UeUseCases.Create;

public class CreateUeUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Ue> ExecuteAsync(string numeroUe, string intitule)
    {
        var ue = new Ue
        {
            NumeroUe = numeroUe,
            Intitule = intitule
        };

        return await ExecuteAsync(ue);
    }

    public async Task<Ue> ExecuteAsync(Ue ue)
    {
        await CheckBusinessRules(ue);

        Ue u = await repositoryFactory.UeRepository().CreateAsync(ue);

        repositoryFactory.SaveChangesAsync().Wait();

        return u;
    }

    private async Task CheckBusinessRules(Ue ue)
    {
        ArgumentNullException.ThrowIfNull(ue);
        ArgumentNullException.ThrowIfNull(ue.NumeroUe);
        ArgumentNullException.ThrowIfNull(ue.Intitule);
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(repositoryFactory.UeRepository());

        // Vérification du numéro de l'UE
        List<Ue> existe = await repositoryFactory.UeRepository()
            .FindByConditionAsync(u => u.NumeroUe.Equals(ue.NumeroUe));

        if (existe is { Count: > 0 })
            throw new DuplicateNumeroUeException(
                "Ce numéro d'UE existe déjà");

        // Vérification de l'intitulé
        if (ue.Intitule.Length <= 3)
            throw new InvalidIntituleUeException(
                "L'intitulé doit contenir plus de 3 caractères");
    }
}