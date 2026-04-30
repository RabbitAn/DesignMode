namespace AbstractFactory;

public class TestDevice : DeviceBase
{
    public override string Name { get; }
    public override string Description { get; }

    public TestDevice()
    {
        Name = "EOL";
        Description = "EOL测试设备";
    }

    public override async Task<bool> ConnAsync()
    {
        Console.WriteLine($"{Name}连接中......！");
        await Task.Delay(3000);
        Console.WriteLine($"{Name}连接成功......！");
        return true;
    }

    public override async Task Disconnect()
    {
        Console.WriteLine($"{Name}断开连接中......!");
        await Task.Delay(3000);
        Console.WriteLine($"{Name}断开成功......！");
    }

    public override async Task<bool> ExecutionAsync()
    {
        Console.WriteLine($"{Name}执行逻辑中......!");
        await Task.Delay(3000);
        Console.WriteLine($"{Name}执行逻辑成功......！");
        return true;
    }
}