namespace AbstractFactory;

public class Device
{
    //设备名称
    public string Name { get; set; }=string.Empty;

    //设备编号
    public string DeviceNo { get; set; }=string.Empty;

    //设备类型
    public DeviceType DeviceType { get; set; }

    //设备生产日期
    public DateTime DateTimeCt { get; set; }

    //设备改造日期
    public DateTime DateTimeUt { get; set; }
    
    
}

public enum DeviceType
{
    单机设备,
    产线设备
}