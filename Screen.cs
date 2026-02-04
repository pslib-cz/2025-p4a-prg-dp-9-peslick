using System;

namespace SmartThermostatUI;

public abstract class Screen
{
    public void Show()
    {
        using var hw = new HardwareSession();

        hw.ConnectSensors();
        RenderContent(hw);
    }

    protected abstract void RenderContent(HardwareSession hw);
}
