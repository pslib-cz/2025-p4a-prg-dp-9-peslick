using System;

namespace SmartThermostatUI;

public sealed class TemperatureSettingsScreen : Screen
{
    protected override void RenderContent(HardwareSession hw)
    {
        Console.WriteLine("2) Vykreslení obsahu: Nastavení teploty");
        Console.WriteLine("   - Aktuální teplota: 22°C");
        Console.WriteLine("   - Cílová teplota: 24°C");
    }
}
