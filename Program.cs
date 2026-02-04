using SmartThermostatUI;

var manager = new ScreenManager();

while (true)
{
    
    Console.WriteLine("\nVyber obrazovku:");
    Console.WriteLine("1 - Nastavení teploty");
    Console.WriteLine("2 - Úsporný režim");
    Console.WriteLine("0 - Konec");

    Console.Write("Zadej volbu: ");
    var input = Console.ReadLine();
    Console.Clear();
    switch (input)
    {
        case "1":
            manager.NavigateTo(new TemperatureSettingsScreen());
            break;

        case "2":
            manager.NavigateTo(new EcoModeScreen());
            break;

        case "0":
            Console.WriteLine("Ukončuji aplikaci...");
            return;

        default:
            Console.WriteLine("Neplatná volba, zkus to znovu.");
            break;
    }
}
