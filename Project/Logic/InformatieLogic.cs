public class InformatieLogic
{
    private InformatieAccess _access = new();

    // Geeft de details van een vlucht. Geen geldige vlucht geeft null.
    public VluchtInformatieModel? GetVluchtInformatie(int vluchtId)
    {
        if (vluchtId <= 0)
            return null;

        return _access.GetVluchtInformatie(vluchtId);
    }
}
