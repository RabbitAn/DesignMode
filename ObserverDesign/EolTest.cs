namespace ObserverDesign;

public class EolTest:IObserve
{
    public string Name { get; set; }
    public string Description { get; set; }
    
    public EolTest()
    {
        Name = "EOL测试设备";
        Description = "用于测试产品连接内阻等信息";
    }

    public Task DeviceInfo(string message)
    {
        Console.WriteLine($"{Name}收到了消息:{message}");
        return Task.CompletedTask;
    }

   
}