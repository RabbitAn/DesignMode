namespace AbstractFactory;

public abstract class DeviceBase
{
    //设备名称
    public abstract string Name { get; }
    
    //设备描述
    public abstract string Description { get; }

    //连接设备
    public abstract  Task<bool> ConnAsync();
    
    //断开设备
    public abstract Task Disconnect();
    
    //执行逻辑
    public abstract Task<bool> ExecutionAsync();


}