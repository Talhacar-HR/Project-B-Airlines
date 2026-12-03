public class DrawTableLogic
{
    public (string Header, List<string> Rows) DrawTable(List<List<string>> data, string type, bool keuzemenu = false)
    {
        string header = "";
        List<string> rows = [];

        string indentHeader = keuzemenu ? "  " : "";
        string indentRow = keuzemenu ? "--" : "";

        if (type == "vliegtuig")
        {
            int modelWidth = data.Max(vliegtuig => vliegtuig[0].Length);
            int merkWidth = data.Max(vliegtuig => vliegtuig[1].Length);
            int staartnummerWidth = data.Max(vliegtuig => vliegtuig[2].Length);
            int locatieWidth = data.Max(vliegtuig => vliegtuig[3].Length);

            string headerModel = data[0][0].PadRight(modelWidth);
            string headerMerk = data[0][1].PadRight(merkWidth);
            string headerStaartnummer = data[0][2].PadRight(staartnummerWidth);
            string headerLocatie = data[0][3].PadRight(locatieWidth);

            header = $"\n{headerModel}{indentHeader} | {headerMerk} | {headerStaartnummer} | {headerLocatie}";
            header += $"\n{new string('-', modelWidth)}{indentRow}-+-{new string('-', merkWidth)}-+-{new string('-', staartnummerWidth)}-+-{new string('-', locatieWidth)}";

            foreach (List<string> vliegtuigList in data.Skip(1))
            {
                string model = vliegtuigList[0].PadRight(modelWidth);
                string merk = vliegtuigList[1].PadRight(merkWidth);
                string staartnummer = vliegtuigList[2].PadRight(staartnummerWidth);
                string locatie = vliegtuigList[3].PadRight(locatieWidth);

                rows.Add($"{model} | {merk} | {staartnummer} | {locatie}");
            }
        }
        else if (type == "vlucht")
        {
            int vluchtNummerWidth = data.Max(vlucht => vlucht[0].Length);
            int vertrekWidth = data.Max(vlucht => vlucht[1].Length);
            int bestemmingWidth = data.Max(vlucht => vlucht[2].Length);
            int datumWidth = data.Max(vlucht => vlucht[3].Length);
            int vertrektijdWidth = data.Max(vlucht => vlucht[4].Length);
            int prijsWidth = data.Max(vlucht => vlucht[5].Length);

            string vluchtNummer = data[0][0].PadRight(vluchtNummerWidth);
            string vertrek = data[0][1].PadRight(vertrekWidth);
            string bestemming = data[0][2].PadRight(bestemmingWidth);
            string datum = data[0][3].PadRight(datumWidth);
            string vertrektijd = data[0][4].PadRight(vertrektijdWidth);
            string prijs = data[0][5].PadRight(prijsWidth);

            header = $"\n{vluchtNummer}{indentHeader} | {vertrek} | {bestemming} | {datum} | {vertrektijd} | {prijs}";
            header += $"\n{new string('-', vluchtNummerWidth)}{indentRow}-+-{new string('-', vertrekWidth)}-+-{new string('-', bestemmingWidth)}-+-{new string('-', datumWidth)}-+-{new string('-', vertrektijdWidth)}-+-{new string('-', prijsWidth)}";

            foreach (List<string> vluchtList in data.Skip(1))
            {
                string flightNumber = vluchtList[0].PadRight(vluchtNummerWidth);
                string origin = vluchtList[1].PadRight(vertrekWidth);
                string destination = vluchtList[2].PadRight(bestemmingWidth);
                string date = vluchtList[3].PadRight(datumWidth);
                string departureTime = vluchtList[4].PadRight(vertrektijdWidth);
                string price = vluchtList[5].PadRight(prijsWidth);

                rows.Add($"{flightNumber} | {origin} | {destination} | {date} | {departureTime} | {price}");
            }
        }

        return (header, rows);
    }
}