public class VliegtuigOverzichtModel
{
    public VliegtuigenModel Vliegtuig { get; set; }

    public VliegtuigModel Type { get; set; }

    public List<VliegtuigVluchtModel> Vluchten { get; set; }

    public VliegtuigOverzichtModel(VliegtuigenModel vliegtuig, VliegtuigModel type)
    {
        Vliegtuig = vliegtuig;
        Type = type;
        Vluchten = new List<VliegtuigVluchtModel>();
    }
}
