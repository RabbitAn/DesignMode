namespace ObserverDesign;

public interface IObserve
{
    //设备名称
    public string Name { get; set; }
    
    //设备描述
    public string Description { get; set; }
    
    //设备报错
    Task DeviceInfo(string message);

}