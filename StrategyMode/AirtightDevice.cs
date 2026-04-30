namespace StrategyMode;

public class AirtightDevice : IDevice
{
    public string Name { get; set; }
    public string Description { get; set; }

    public AirtightDevice()
    {
        Name = "气密设备";
        Description = "用于检测产品的气密性的";
    }

    public async Task<bool> ConnectAsync()
    {
        Console.WriteLine($"{Name}连接中......!");
        await Task.Delay(3000);
        Console.WriteLine($"{Name}连接成功！");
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