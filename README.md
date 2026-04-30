# DesignMode（设计模式）

C# 设计模式学习项目，基于 .NET 10 实现。本项目通过具体示例演示了常见设计模式的应用场景和实现方式。

## 项目结构

```
DesignMode/
├── DesignMode/           # 主程序入口
├── AbstractFactory/      # 抽象工厂模式
├── StrategyMode/         # 策略模式
├── ObserverDesign/       # 观察者模式（经典实现）
└── ObserverAction/       # 观察者模式（Action委托实现）
```

## 设计模式详解

### 1. 抽象工厂模式（Abstract Factory）

**定义**：提供一个创建一系列相关或相互依赖对象的接口，而无需指定它们具体的类。

**项目示例**：

```
AbstractFactory/
├── IDeviceFactory.cs     # 抽象工厂接口
├── DeviceFactory.cs      # 具体工厂
├── DeviceBase.cs         # 抽象产品
├── TestDevice.cs         # 具体产品
└── Device.cs             # 领域模型
```

**类图**：

```
┌─────────────────┐       ┌─────────────────┐
│  IDeviceFactory │       │    DeviceBase   │
├─────────────────┤       ├─────────────────┤
│ +CreateDevice() │──────>│ +Name           │
└─────────────────┘       │ +Description    │
        △                 │ +ConnAsync()    │
        │                 │ +Disconnect()   │
┌─────────────────┐       │ +ExecutionAsync()│
│  DeviceFactory  │       └─────────────────┘
├─────────────────┤               △
│ +CreateDevice() │               │
└─────────────────┘       ┌─────────────────┐
                          │   TestDevice    │
                          ├─────────────────┤
                          │ +ConnAsync()    │
                          │ +Disconnect()   │
                          │ +ExecutionAsync()│
                          └─────────────────┘
```

**使用场景**：当系统需要独立于其产品的创建、组合和表示时，例如设备管理系统中的不同类型设备。

---

### 2. 策略模式（Strategy）

**定义**：定义一系列算法，把它们一个个封装起来，并且使它们可相互替换。

**项目示例**：

```
StrategyMode/
├── IDevice.cs            # 策略接口
├── AirtightDevice.cs     # 具体策略A（气密设备）
├── TightenDevice.cs      # 具体策略B（拧紧设备）
└── Main.cs               # 上下文
```

**类图**：

```
┌─────────────────┐
│     IDevice     │
├─────────────────┤
│ +Name           │
│ +Description    │
│ +ConnectAsync() │
│ +DisconnectAsync()│
│ +ExecutionAsync()│
└─────────────────┘
         △
    ┌────┴────┐
    │         │
┌───┴───┐ ┌───┴───────┐
│Airtight│ │TightenDevice│
│Device │ │           │
└───────┘ └───────────┘
```

**使用方式**：

```csharp
Main main = new Main();
await main.ConnDevice(new AirtightDevice());  // 使用气密设备策略
await main.ConnDevice(new TightenDevice());   // 使用拧紧设备策略
```

**使用场景**：当需要在运行时选择算法，或有多个类只在行为上有差异时。

---

### 3. 观察者模式（Observer）- 经典实现

**定义**：定义对象间的一种一对多的依赖关系，当一个对象的状态发生改变时，所有依赖于它的对象都得到通知并被自动更新。

**项目示例**：

```
ObserverDesign/
├── IObserve.cs           # 观察者接口
├── INewPublish.cs        # 主题接口
├── NewPublish.cs         # 具体主题
├── EolTest.cs            # 具体观察者A
├── PhotographicEquipment.cs  # 具体观察者B
└── MainObserver.cs       # 客户端
```

**类图**：

```
┌─────────────────┐       ┌─────────────────┐
│   INewPublish   │       │    IObserve     │
├─────────────────┤       ├─────────────────┤
│ +Message        │       │ +Name           │
│ +AddRegister()  │──────>│ +Description    │
│ +RemoveRegister()│      │ +DeviceInfo()   │
│ +Publish()      │       └─────────────────┘
└─────────────────┘               △
         △                        │
         │                 ┌──────┴──────┐
┌─────────────────┐        │             │
│   NewPublish    │   ┌────┴───┐   ┌─────┴────┐
├─────────────────┤   │EolTest │   │Photographic│
│ -_observers     │   └────────┘   │Equipment │
│ +Message        │                └──────────┘
└─────────────────┘
```

**使用方式**：

```csharp
INewPublish publish = new NewPublish();
publish.AddRegister(new EolTest());              // 注册观察者
publish.AddRegister(new PhotographicEquipment());
publish.Message = "C#发布了10.0";                 // 触发通知
```

**使用场景**：事件处理系统、消息订阅发布、UI 通知机制。

---

### 4. 观察者模式（Action委托实现）

**特点**：使用 C# 的 `Action<T>` 委托实现观察者模式，代码更简洁。

**项目示例**：

```
ObserverAction/
├── INoticafitionChannel.cs   # 通知渠道接口
├── Computer.cs               # 数据模型
├── ComputerMonitor.cs        # 监控器（主题）
├── MsiComputer.cs            # 观察者A
├── DellComputer.cs           # 观察者B
└── MainObserverAction.cs     # 客户端
```

**类图**：

```
┌──────────────────────┐
│ INoticafitionChannel<T>│
├──────────────────────┤
│ +Publish(T message)  │
└──────────────────────┘
           △
     ┌─────┴─────┐
     │           │
┌────┴────┐ ┌────┴────┐
│MsiComputer│ │DellComputer│
└─────────┘ └─────────┘

┌─────────────────┐
│ ComputerMonitor │
├─────────────────┤
│ -_action        │
│ +Subscribe()    │
└─────────────────┘
```

**使用方式**：

```csharp
Action<Computer> combined = _msi.Publish;
combined += _dell.Publish;                    // 多播委托

ComputerMonitor monitor = new ComputerMonitor(combined);
monitor.Subscribe(new Computer { Ram = 8 });  // 触发通知
```

**优势**：利用 C# 委托的多播特性，无需手动维护观察者列表。

---

## 快速开始

### 环境要求

- .NET 10 SDK
- Windows / Linux / macOS

### 运行项目

```bash
# 克隆仓库
git clone https://github.com/RabbitAn/DesignMode.git
cd DesignMode

# 构建解决方案
dotnet build DesignMode.sln

# 运行主程序
dotnet run --project DesignMode
```

### 运行单个模块

```bash
# 仅构建某个项目
dotnet build AbstractFactory
dotnet build StrategyMode
dotnet build ObserverDesign
dotnet build ObserverAction
```

## 设计原则

本项目示例遵循以下设计原则：

| 原则 | 说明 |
|------|------|
| **开闭原则（OCP）** | 对扩展开放，对修改关闭。新增设备类型只需添加新类，无需修改现有代码。 |
| **单一职责原则（SRP）** | 每个类只负责一项职责，如工厂只负责创建，设备只负责执行。 |
| **依赖倒置原则（DIP）** | 高层模块依赖抽象接口，而非具体实现。 |
| **里氏替换原则（LSP）** | 子类可以无缝替换父类，不影响程序正确性。 |

## 扩展指南

### 新增设备类型（抽象工厂模式）

1. 继承 `DeviceBase` 创建新设备类
2. 在 `DeviceFactory.CreateDevice()` 中添加创建逻辑

### 新增策略（策略模式）

1. 实现 `IDevice` 接口
2. 调用时传入新的策略实例

### 新增观察者

**经典实现**：
1. 实现 `IObserve` 接口
2. 调用 `AddRegister()` 注册

**Action实现**：
1. 实现 `INoticafitionChannel<T>` 接口
2. 将 `Publish` 方法添加到委托

## 许可证

MIT License
