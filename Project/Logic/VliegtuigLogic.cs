public class VliegtuigLogic
{
    private VliegtuigAccess _access = new();

    public VliegtuigLogic()
    {
    }

    public List<VliegtuigModel> GetAll()
    {
        return _access.GetAll();
    }

    public bool Exists(int id)
    {
        return _access.Exists(id);
    }

    public VliegtuigModel? GetById(int id)
    {
        return _access.GetById(id);
    }
}
