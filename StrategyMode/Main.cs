namespace StrategyMode;

public class Main
{
    public Main()
    {
        ConnDevice(new AirtightDevice()).Wait();
    }
    
    public async Task ConnDevice(IDevice device)
    {
        await device.ConnectAsync();
        await device.ExecutionAsync();
        await device.DisconnectAsync();
    }
}