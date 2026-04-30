namespace ObserverDesign;

public class PhotographicEquipment:IObserve
{
    public string Name { get; set; }
    public string Description { get; set; }

    public PhotographicEquipment()
    {
        Name = "拍照设备";
        Description = "用于视觉检测的设备";
    }
    public Task DeviceInfo(string message)
    {
        Console.WriteLine($"{Name}收到了消息:{message}");
        return Task.CompletedTask;
    }

}