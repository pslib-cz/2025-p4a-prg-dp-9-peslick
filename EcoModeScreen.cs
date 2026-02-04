using System;

namespace SmartThermostatUI;

public sealed class EcoModeScreen : Screen
{
    protected override void RenderContent(HardwareSession hw)
    {
        Console.WriteLine("2) Vykreslení obsahu: Úsporný režim");
        Console.WriteLine("   - Režim: ECO (nižší spotřeba)");
    }
}
