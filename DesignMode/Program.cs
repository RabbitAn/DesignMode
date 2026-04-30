using AbstractFactory;
using Observer;
using ObserverDesign;
using StrategyMode;

Console.WriteLine("开始设计模式");
//
// IDeviceFactory factory = new DeviceFactory();
//
// var device = factory.CreateDevice("测试设备");
//
// await device.ConnAsync();
//
// await device.ExecutionAsync();
//
// await device.Disconnect();
//
// Main main = new Main();
//
// MainObserver  mainObserver = new MainObserver();

MainObserverAction mainObserverAction = new MainObserverAction();