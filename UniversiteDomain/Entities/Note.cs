namespace UniversiteDomain.Entities;

public class Note
{
    public float Valeur { get; set; }

    public Etudiant Etudiant { get; set; } = null!;
    public Ue Ue { get; set; } = null!;
}