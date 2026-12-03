public class VliegtuigenLogic
{
    private VliegtuigenAccess _access = new();

    public VliegtuigenLogic()
    {
    }

    public List<VliegtuigenModel> ShowAll()
    {
        return _access.ShowAll();
    }
}
