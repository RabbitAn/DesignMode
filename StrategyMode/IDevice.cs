namespace StrategyMode;

public interface IDevice
{
    //设备名称
    public string Name { get; set; }
    
    //设备描述
    public string Description { get; set; }
    
    //连接设备
    Task<bool> ConnectAsync();
    
    //断开设备
    Task<bool> DisconnectAsync();
    
    //执行设备
    Task<bool> ExecutionAsync();
}