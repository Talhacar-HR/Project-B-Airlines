public class VliegtuigenLogic
{
    private VliegtuigenAccess _access = new();

    public VliegtuigenLogic()
    {
    }

    public List<VliegtuigenModel> GetAll()
    {
        return _access.GetAll();
    }

    public void Add(VliegtuigenModel plane)
    {
        _access.Add(plane);
    }

    public bool CheckStaartnummer(string staartnummer)
    {
        return _access.CheckStaartNummer(staartnummer);
    }

    public bool Update(VliegtuigenModel plane)
    {
        return _access.Update(plane);
    }
}
