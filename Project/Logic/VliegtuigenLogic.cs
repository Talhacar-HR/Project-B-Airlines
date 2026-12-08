public class VliegtuigenLogic
{
    private VliegtuigenAccess _access = new();

    public VliegtuigenLogic()
    {
    }

    public void Add(VliegtuigenModel plane)
    {
        _access.Add(plane);
    }

    public bool Update(VliegtuigenModel plane)
    {
        return _access.Update(plane);
    }

    public bool CheckStaartnummer(string staartnummer)
    {
        return _access.CheckStaartNummer(staartnummer);
    }

    public List<VliegtuigenModel> GetAll()
    {
        return _access.GetAll();
    }

    public VliegtuigenModel? GetById(int id)
    {
        return _access.GetById(id);
    }

    public int GetVliegtuigType(int vliegtuigenId)
    {
        VliegtuigenModel? vliegtuig = _access.GetById(vliegtuigenId);
        if (vliegtuig == null)
        {
            return 0;
        }

        return vliegtuig.VliegtuigID;
    }

    public bool IsInFlight(VliegtuigenModel currentPlane)
    {
        return _access.IsInFlight(currentPlane);
    }
}
