namespace StrategyMode;

public class TightenDevice:IDevice
{
    public string Name { get; set; }
    public string Description { get; set; }

    public TightenDevice()
    {
        Name="拧紧抢";
        Description="用于拧紧螺丝的";
    }

    public async Task<bool> ConnectAsync()
    {
        Console.WriteLine($"{Name}连接中......!");
        await Task.Delay(3000);
        Console.WriteLine($"{Name}连接成功!");
        return true;
    }

    public async Task<bool> DisconnectAsync()
    {
        Console.WriteLine($"{Name}断开连接中......!");
        await Task.Delay(3000);
        Console.WriteLine($"{Name}断开成功!");
        return true;
    }

    public async Task<bool> ExecutionAsync()
    {
        Console.WriteLine($"{Name}执行操作中......!");
        await Task.Delay(3000);
        Console.WriteLine($"{Name}执行操作成功!");
        return true;
    }
}