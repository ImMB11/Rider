namespace UniversiteDomain.Entities;

public class Ue
{
    public long Id { get; set; }
    public string NumeroUe { get; set; } = String.Empty;
    public string Intitule { get; set; } = String.Empty;

    public List<Parcours>? EnseigneeDans { get; set; } = new();

    // Une UE peut contenir plusieurs notes
    public List<Note>? Notes { get; set; } = new();

    public override string ToString()
    {
        return "ID "+Id +" : "+NumeroUe+" - "+Intitule;
    }
}