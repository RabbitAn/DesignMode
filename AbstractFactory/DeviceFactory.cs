namespace AbstractFactory;

public class DeviceFactory : IDeviceFactory
{
    public DeviceBase CreateDevice(string name)
    {
        switch (name)
        {
            case "测试设备":
                TestDevice td = new TestDevice();
                return td;
            default: return null;
        }
    }
}