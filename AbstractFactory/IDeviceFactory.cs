namespace AbstractFactory;

public interface IDeviceFactory
{
    DeviceBase CreateDevice(string name);
}