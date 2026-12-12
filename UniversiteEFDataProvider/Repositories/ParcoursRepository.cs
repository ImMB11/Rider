using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.ParcoursExceptions;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

public class ParcoursRepository(UniversiteDbContext context)
    : Repository<Parcours>(context), IParcoursRepository
{
    // Ajout d'un étudiant dans un parcours
    public async Task<Parcours> AddEtudiantAsync(
        Parcours parcours, Etudiant etudiant)
    {
        return await AddEtudiantAsync(parcours.Id, etudiant.Id);
    }

    public async Task<Parcours> AddEtudiantAsync(
        long idParcours, long idEtudiant)
    {
        return await AddEtudiantAsync(idParcours, new long[] { idEtudiant });
    }

    // Ajout de plusieurs étudiants dans un parcours
    public async Task<Parcours> AddEtudiantAsync(
        Parcours? parcours, List<Etudiant> etudiants)
    {
        ArgumentNullException.ThrowIfNull(parcours);

        long[] idEtudiants = etudiants.Select(e => e.Id).ToArray();

        return await AddEtudiantAsync(parcours.Id, idEtudiants);
    }

    public async Task<Parcours> AddEtudiantAsync(
        long idParcours, long[] idEtudiants)
    {
        ArgumentNullException.ThrowIfNull(Context.Parcours);
        ArgumentNullException.ThrowIfNull(Context.Etudiants);

        Parcours parcours = await Context.Parcours.FindAsync(idParcours)
            ?? throw new ParcoursNotFoundException(idParcours.ToString());

        await Context.Entry(parcours)
            .Collection(p => p.Inscrits).LoadAsync();

        List<Etudiant> etudiants = new();

        foreach (long id in idEtudiants)
        {
            Etudiant etudiant = await Context.Etudiants.FindAsync(id)
                ?? throw new EtudiantNotFoundException(id.ToString());

            etudiants.Add(etudiant);
        }

        foreach (Etudiant etudiant in etudiants)
        {
            etudiant.ParcoursSuivi = parcours;
        }

        await Context.SaveChangesAsync();

        return parcours;
    }

    // Ajout d'une UE dans un parcours
    public async Task<Parcours> AddUeAsync(Parcours parcours, Ue ue)
    {
        return await AddUeAsync(parcours.Id, ue.Id);
    }

    public async Task<Parcours> AddUeAsync(long idParcours, long idUe)
    {
        return await AddUeAsync(idParcours, new long[] { idUe });
    }

    // Ajout de plusieurs UE dans un parcours
    public async Task<Parcours> AddUeAsync(
        Parcours? parcours, List<Ue> ues)
    {
        ArgumentNullException.ThrowIfNull(parcours);

        long[] idUes = ues.Select(u => u.Id).ToArray();

        return await AddUeAsync(parcours.Id, idUes);
    }

    public async Task<Parcours> AddUeAsync(
        long idParcours, long[] idUes)
    {
        ArgumentNullException.ThrowIfNull(Context.Parcours);
        ArgumentNullException.ThrowIfNull(Context.Ues);

        Parcours parcours = await Context.Parcours.FindAsync(idParcours)
            ?? throw new ParcoursNotFoundException(idParcours.ToString());

        await Context.Entry(parcours)
            .Collection(p => p.UesEnseignees).LoadAsync();

        List<Ue> ues = new();

        foreach (long id in idUes)
        {
            Ue ue = await Context.Ues.FindAsync(id)
                ?? throw new UeNotFoundException(id.ToString());

            ues.Add(ue);
        }

        parcours.UesEnseignees ??= new();

        foreach (Ue ue in ues)
        {
            parcours.UesEnseignees.Add(ue);
        }

        await Context.SaveChangesAsync();

        return parcours;
    }
}