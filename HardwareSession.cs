using System;

namespace SmartThermostatUI;

public sealed class HardwareSession : IDisposable
{
    private bool _connected;

    public void ConnectSensors()
    {
        if (_connected) return;
        _connected = true;
        Console.WriteLine("1) Inicializace hardwaru: připojení k senzorům");
    }

    public void DisconnectSensors()
    {
        if (!_connected) return;
        _connected = false;
        Console.WriteLine("3) Uvolnění paměti: odpojení senzorů");
    }

    public void Dispose()
    {
        DisconnectSensors();
        GC.SuppressFinalize(this);
    }
}
