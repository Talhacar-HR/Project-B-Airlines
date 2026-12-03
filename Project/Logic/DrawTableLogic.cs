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
        else if (type == "vliegveld")
        {
            int naamWidth = data.Max(vliegveld => vliegveld[0].Length);
            int stadWidth = data.Max(vliegveld => vliegveld[1].Length);
            int landWidth = data.Max(vliegveld => vliegveld[2].Length);
            int afkortingWidth = data.Max(vliegveld => vliegveld[3].Length);

            string naam = data[0][0].PadRight(naamWidth);
            string stad = data[0][1].PadRight(stadWidth);
            string land = data[0][2].PadRight(landWidth);
            string afkorting = data[0][3].PadRight(afkortingWidth);
            header = $"\n{naam} | {stad} | {land} | {afkorting}";
            header += $"\n{new string('-', naamWidth)}-+-{new string('-', stadWidth)}-+-{new string('-', landWidth)}-+-{new string('-', afkortingWidth)}";

            foreach (List<string> vliegveldList in data.Skip(1))
            {
                string airportName = vliegveldList[0].PadRight(naamWidth);
                string city = vliegveldList[1].PadRight(stadWidth);
                string country = vliegveldList[2].PadRight(landWidth);
                string airportCode = vliegveldList[3].PadRight(afkortingWidth);

                rows.Add($"{airportName} | {city} | {country} | {airportCode}");
            }
        }
        else if (type == "reservering")
        {
            int boekingscodeWidth = data.Max(reservering => reservering[0].Length);
            int vluchtWidth = data.Max(reservering => reservering[1].Length);
            int statusWidth = data.Max(reservering => reservering[2].Length);
            int aangemaaktOpWidth = data.Max(reservering => reservering[3].Length);

            string headerBoekingscode = data[0][0].PadRight(boekingscodeWidth);
            string headerVlucht = data[0][1].PadRight(vluchtWidth);
            string headerStatus = data[0][2].PadRight(statusWidth);
            string headerAangemaaktOp = data[0][3].PadRight(aangemaaktOpWidth);
            header = $"\n{headerBoekingscode} | {headerVlucht} | {headerStatus} | {headerAangemaaktOp}";
            header += $"\n{new string('-', boekingscodeWidth)}-+-{new string('-', vluchtWidth)}-+-{new string('-', statusWidth)}-+-{new string('-', aangemaaktOpWidth)}";

            foreach (List<string> reserveringList in data.Skip(1))
            {
                string boekingscode = reserveringList[0].PadRight(boekingscodeWidth);
                string vlucht = reserveringList[1].PadRight(vluchtWidth);
                string status = reserveringList[2].PadRight(statusWidth);
                string aangemaaktOp = reserveringList[3].PadRight(aangemaaktOpWidth);

                rows.Add($"{boekingscode} | {vlucht} | {status} | {aangemaaktOp}");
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
        else if (type == "vluchtbeheer")
        {
            int vluchtNummerWidth = data.Max(vlucht => vlucht[0].Length);
            int modelWidth = data.Max(vlucht => vlucht[1].Length);
            int staartnummerWidth = data.Max(vlucht => vlucht[2].Length);
            int vertrekWidth = data.Max(vlucht => vlucht[3].Length);
            int bestemmingWidth = data.Max(vlucht => vlucht[4].Length);
            int datumWidth = data.Max(vlucht => vlucht[5].Length);
            int vertrektijdWidth = data.Max(vlucht => vlucht[6].Length);
            int vertragingWidth = data.Max(vlucht => vlucht[7].Length);

            string vluchtNummer = data[0][0].PadRight(vluchtNummerWidth);
            string model = data[0][1].PadRight(modelWidth);
            string staartnummer = data[0][2].PadRight(staartnummerWidth);
            string vertrek = data[0][3].PadRight(vertrekWidth);
            string bestemming = data[0][4].PadRight(bestemmingWidth);
            string datum = data[0][5].PadRight(datumWidth);
            string vertrektijd = data[0][6].PadRight(vertrektijdWidth);
            string vertraging = data[0][7].PadRight(vertragingWidth);
            header = $"\n{vluchtNummer} | {model} | {staartnummer} | {vertrek} | {bestemming} | {datum} | {vertrektijd} | {vertraging}";
            header += $"\n{new string('-', vluchtNummerWidth)}-+-{new string('-', modelWidth)}-+-{new string('-', staartnummerWidth)}-+-{new string('-', vertrekWidth)}-+-{new string('-', bestemmingWidth)}-+-{new string('-', datumWidth)}-+-{new string('-', vertrektijdWidth)}-+-{new string('-', vertragingWidth)}";

            foreach (List<string> vluchtList in data.Skip(1))
            {
                string flightNumber = vluchtList[0].PadRight(vluchtNummerWidth);
                string planeModel = vluchtList[1].PadRight(modelWidth);
                string tailNumber = vluchtList[2].PadRight(staartnummerWidth);
                string origin = vluchtList[3].PadRight(vertrekWidth);
                string destination = vluchtList[4].PadRight(bestemmingWidth);
                string date = vluchtList[5].PadRight(datumWidth);
                string departureTime = vluchtList[6].PadRight(vertrektijdWidth);
                string delay = vluchtList[7].PadRight(vertragingWidth);

                rows.Add($"{flightNumber} | {planeModel} | {tailNumber} | {origin} | {destination} | {date} | {departureTime} | {delay}");
            }
        }

        return (header, rows);
    }
}