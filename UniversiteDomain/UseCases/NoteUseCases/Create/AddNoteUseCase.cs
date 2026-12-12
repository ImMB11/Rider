using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteDomain.Exceptions.NoteExceptions;

namespace UniversiteDomain.UseCases.NoteUseCases.Create;

public class AddNoteUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Note> ExecuteAsync(
        Etudiant etudiant, Ue ue, float valeur)
    {
        ArgumentNullException.ThrowIfNull(etudiant);
        ArgumentNullException.ThrowIfNull(ue);

        return await ExecuteAsync(etudiant.Id, ue.Id, valeur);
    }

    public async Task<Note> ExecuteAsync(
        long idEtudiant, long idUe, float valeur)
    {
        await CheckBusinessRules(idEtudiant, idUe, valeur);

        Etudiant? etudiant = await repositoryFactory
            .EtudiantRepository().FindAsync(idEtudiant);

        Ue? ue = await repositoryFactory
            .UeRepository().FindAsync(idUe);

        if (etudiant == null)
            throw new EtudiantNotFoundException(idEtudiant.ToString());

        if (ue == null)
            throw new UeNotFoundException(idUe.ToString());

        Note note = new Note
        {
            Etudiant = etudiant,
            Ue = ue,
            Valeur = valeur
        };

        Note noteCree = await repositoryFactory
            .NoteRepository().CreateAsync(note);

        await repositoryFactory.SaveChangesAsync();

        return noteCree;
    }

    private async Task CheckBusinessRules(
        long idEtudiant, long idUe, float valeur)
    {
        // Vérification des paramètres
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idEtudiant);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idUe);

        // Vérification des datasources
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(repositoryFactory.EtudiantRepository());
        ArgumentNullException.ThrowIfNull(repositoryFactory.UeRepository());
        ArgumentNullException.ThrowIfNull(repositoryFactory.NoteRepository());

        // Vérification de l'existence de l'étudiant
        List<Etudiant> etudiants = await repositoryFactory
            .EtudiantRepository()
            .FindByConditionAsync(e => e.Id.Equals(idEtudiant));

        if (etudiants is { Count: 0 })
            throw new EtudiantNotFoundException(idEtudiant.ToString());

        // Vérification de l'existence de l'UE
        List<Ue> ues = await repositoryFactory
            .UeRepository()
            .FindByConditionAsync(u => u.Id.Equals(idUe));

        if (ues is { Count: 0 })
            throw new UeNotFoundException(idUe.ToString());

        // Règle 1 : une seule note par étudiant et par UE
        List<Note> notes = await repositoryFactory
            .NoteRepository()
            .FindByConditionAsync(n =>
                n.Etudiant.Id.Equals(idEtudiant)
                && n.Ue.Id.Equals(idUe));

        if (notes is { Count: > 0 })
            throw new DuplicateNoteException(
                "L'étudiant possède déjà une note dans cette UE");

        // Règle 2 : la note doit être comprise entre 0 et 20
        if (!(valeur >= 0 && valeur <= 20))
            throw new InvalidValeurNoteException(
                "La note doit être comprise entre 0 et 20");

        // Règle 3 : l'UE doit appartenir au parcours de l'étudiant
        List<Etudiant> inscrits = await repositoryFactory
            .EtudiantRepository()
            .FindByConditionAsync(e =>
                e.Id.Equals(idEtudiant)
                && e.ParcoursSuivi != null
                && e.ParcoursSuivi.UesEnseignees != null
                && e.ParcoursSuivi.UesEnseignees
                    .Any(u => u.Id.Equals(idUe)));

        if (inscrits is { Count: 0 })
            throw new UeHorsParcoursException(
                "Cette UE n'appartient pas au parcours de l'étudiant");
    }
}