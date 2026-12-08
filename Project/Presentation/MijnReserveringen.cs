static class MijnReserveringen
{
    static private ReserveringLogic reserveringLogic = new ReserveringLogic();
    static private DrawTableLogic drawTableLogic = new DrawTableLogic();

    public static string Start()
    {
        List<ReserveringModel> reserveringen = reserveringLogic.GetMijnReserveringen();

        if (reserveringen.Count == 0)
        {
            return "U heeft nog geen reserveringen.";
        }

        List<List<string>> reservationData = [];
        reservationData.Add(["Boekingscode", "Vlucht", "Status", "Aangemaakt op"]);

        foreach (ReserveringModel reservering in reserveringen)
        {
            reservationData.Add([
                $"{reservering.BoekingsCode}",
                $"{reservering.VluchtID}",
                reservering.Status,
                reservering.AanmaakDatum
            ]);
        }

        var table = drawTableLogic.DrawTable(reservationData, "reservering");
        return $"Mijn reserveringen{table.Header}\n{string.Join("\n", table.Rows)}";
    }
}