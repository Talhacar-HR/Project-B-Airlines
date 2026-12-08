public class VliegtuigVluchtModel
{
    public VluchtModel Vlucht { get; set; }

    public string Van { get; set; }

    public string Naar { get; set; }

    public int Bezet { get; set; }

    public int Vrij { get; set; }

    public int Totaal { get; set; }

    public VliegtuigVluchtModel(VluchtModel vlucht, string van, string naar, int bezet, int totaal)
    {
        Vlucht = vlucht;
        Van = van;
        Naar = naar;
        Bezet = bezet;
        Totaal = totaal;
        Vrij = totaal - bezet;
    }
}
