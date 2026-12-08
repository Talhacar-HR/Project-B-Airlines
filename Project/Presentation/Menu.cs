static class Menu
{
    static public void Start()
    {
        int selectedIndex = 0;
        bool menuRunning = true;
        string feedback = "";
        while (menuRunning)
        {
            AccountModel? currentAccount = AccountsLogic.CurrentAccount;
            List<string> menuChoices = CreateMenuChoices(currentAccount);

            bool menuChoosing = true;
            while (menuChoosing == true)
            {
                PrintTitel();

                if (feedback != "")
                    Console.WriteLine(feedback);
                    Console.WriteLine("");
                Console.WriteLine("Wat wilt u doen? Klik enter om te bevestigen.");

                for (int i = 0; i < menuChoices.Count; i++)
                {
                    string marker = i == selectedIndex ? "> " : "  ";
                    Console.WriteLine($"{marker}{menuChoices[i]}");
                }

                ConsoleKey key = Console.ReadKey(intercept: true).Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex = Math.Max(0, selectedIndex - 1);
                        break;

                    case ConsoleKey.DownArrow:
                        selectedIndex = Math.Min(menuChoices.Count - 1, selectedIndex + 1);
                        break;

                    case ConsoleKey.Enter:
                        menuChoosing = false;
                        break;
                }
            }
            char input = menuChoices[selectedIndex][0];

            if (input == '0')
            {
                Console.WriteLine("Programma wordt afgesloten...");
                menuRunning = false;
            }
            else
            {
                feedback = MenuChoice(input, currentAccount);
            }
        }
    }

    static public List<string> CreateMenuChoices(AccountModel? currentAccount)
    {
        List<string> menuOptions = new();
        if (currentAccount == null)
        {
            menuOptions.Add("1 - Inloggen");
            menuOptions.Add("2 - Registreren");
        }
        else
        {
            menuOptions.Add("1 - Uitloggen");
            if (currentAccount.IsAdmin == 0)
            {
                menuOptions.Add("2 - Vlucht boeken");
                menuOptions.Add("3 - Mijn reserveringen");
                menuOptions.Add("4 - Mijn passagiers");
            }
            menuOptions.Add("8 - Check gebruiker");
            if (currentAccount.IsAdmin == 1)
            {
                menuOptions.Add("9 - Gegevens beheren");
            }
        }
        menuOptions.Add("0 - Programma afsluiten");
        return menuOptions;
    }

    public static string MenuChoice(char input, AccountModel? currentAccount)
    {
        if (input == '1')
        {
            if (currentAccount == null)
                // Inloggen
                return UserLogin.Start();
            else
            {
                // logt de huidige gebtuiker uit.
                AccountsLogic accountsLogic = new AccountsLogic();
                accountsLogic.Logout();
                return "U bent uitgelogd.";
            }
        }
        else if (input == '2')
        {
            if (currentAccount == null)
                // Registeren
                return UserRegistration.Start();
            else if (currentAccount.IsAdmin == 0)
                // Vluchten Bekijken
                return FlightOverview.Start();
            else
                return "Ongeldige invoer.";
        }
        else if (input == '3' && currentAccount != null && currentAccount.IsAdmin == 0)
        {
            return MijnReserveringen.Start();
        }
        else if (input == '4' && currentAccount != null && currentAccount.IsAdmin == 0)
        {
            return MijnPassagiers.Start();
        }
        else if (input == '8' && currentAccount != null)
        {
            string userInfo =
                $"Gebruikersnaam: {currentAccount.FullName}\n" +
                $"Gebruikers Email: {currentAccount.EmailAddress}";

            if (currentAccount.IsAdmin == 1)
                userInfo += "\nGebruikers Admin: True";

            return userInfo;
        }
        else if (input == '9' && currentAccount != null && currentAccount.IsAdmin == 1)
        {
            DataMenu.Start();
        }
        else
        {
            return "Ongeldige invoer.";
        }
        return "";
    }

    public static void PrintTitel(string mijnKeuzes = "")
    {
        try
        {
            Console.Clear();
        }
        catch (IOException) {}
        Console.WriteLine(@$"
        ▀█▀▀▄        █    █                 ▀█                    ▄▀▄   ▀        ▀█   ▀                  
         █▄▄▀ ▄▀▀▀▄ ▀█▀▀ ▀█▀▀ ▄▀▀▀▄ ▀█▄▀▄  ▄▄█  ▀▀▀▄  █▀▄▀▄      █   █ ▀█  ▀█▄▀▄  █  ▀█  █▄▀▀▄ ▄▀▀▀▄ ▄▀▀▀
         █ ▀▄ █   █  █ ▄  █ ▄ █▀▀▀▀  █  ▀ █  █  ▄▀▀█  █ █ █      █▀▀▀█  █   █  ▀  █   █  █   █ █▀▀▀▀  ▀▀▄
         ▀  ▀  ▀▀▀    ▀    ▀   ▀▀▀  ▀▀▀    ▀▀ ▀  ▀▀ ▀ ▀ ▀ ▀      ▀   ▀ ▀▀▀ ▀▀▀   ▀▀▀ ▀▀▀ ▀   ▀  ▀▀▀  ▀▀▀
        ");
        if (mijnKeuzes != "")
        {
            Console.WriteLine(mijnKeuzes);
            Console.WriteLine("");
        }
    }
}