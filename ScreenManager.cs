using System;

namespace SmartThermostatUI;

public sealed class ScreenManager
{
    private Screen? _current;

    public void NavigateTo(Screen next)
    {
        _current = next;
        Console.WriteLine("\n--- Přepnutí obrazovky ---");
        _current.Show();
    }
}
