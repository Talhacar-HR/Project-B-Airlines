public class DrawTableLogic
{
    public string DrawTable(List<List<string>> data, string type)
    {
        string stringedList = "";

        if (type == "vliegtuig")
        {
            int modelWidth = data.Max(vliegtuig => vliegtuig[0].Length);
            int merkWidth = data.Max(vliegtuig => vliegtuig[1].Length);
            int staartnummerWidth = data.Max(vliegtuig => vliegtuig[2].Length);
            int locatieWidth = data.Max(vliegtuig => vliegtuig[3].Length);

            foreach (List<string> vliegtuigList in data.Take(1))
            {
                string model = vliegtuigList[0].PadRight(modelWidth);
                string merk = vliegtuigList[1].PadRight(merkWidth);
                string staartnummer = vliegtuigList[2].PadRight(staartnummerWidth);
                string locatie = vliegtuigList[3].PadRight(locatieWidth);

                stringedList += $"\n{model} | {merk} | {staartnummer} | {locatie}";
            }

            stringedList += $"\n{new string('-', modelWidth)}-+-{new string('-', merkWidth)}-+-{new string('-', staartnummerWidth)}-+-{new string('-', locatieWidth)}";

            foreach (List<string> vliegtuigList in data.Skip(1))
            {
                string model = vliegtuigList[0].PadRight(modelWidth);
                string merk = vliegtuigList[1].PadRight(merkWidth);
                string staartnummer = vliegtuigList[2].PadRight(staartnummerWidth);
                string locatie = vliegtuigList[3].PadRight(locatieWidth);

                stringedList += $"\n{model} | {merk} | {staartnummer} | {locatie}";
            }
        }

        return stringedList;
    }
}