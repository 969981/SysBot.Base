# SysBot.Base API 参考手册

## 📚 目录
1. [快速开始](#快速开始)
2. [连接接口](#连接接口)
3. [控制器命令](#控制器命令)
4. [内存操作](#内存操作)
5. [指针操作](#指针操作)
6. [Bot 管理](#bot-管理)
7. [日志系统](#日志系统)
8. [同步机制](#同步机制)
9. [实用示例](#实用示例)

---

## 快速开始

### 创建 WiFi 连接
```csharp
using SysBot.Base;
using System.Threading;

// 配置连接
var config = new SwitchConnectionConfig 
{ 
    Protocol = SwitchProtocol.WiFi,
    IP = "192.168.1.100",
    Port = 6000
};

// 创建异步连接
ISwitchConnectionAsync connection = config.CreateAsynchronous();

// 连接到设备
connection.Connect();

// 使用连接...
CancellationToken token = CancellationToken.None;
byte[] data = await connection.ReadBytesAsync(0x1000, 100, token);

// 断开连接
connection.Disconnect();
```

### 创建 USB 连接
```csharp
var config = new SwitchConnectionConfig 
{ 
    Protocol = SwitchProtocol.USB,
    Port = 1  // USB 端口号
};

ISwitchConnectionAsync connection = config.CreateAsynchronous();
connection.Connect();
```

### 创建自定义 Bot
```csharp
public class MyBot : SwitchRoutineExecutor<MyBotConfig>
{
    public MyBot(MyBotConfig config) : base(config) { }

    public override async Task InitialStartup(CancellationToken token)
    {
        Log("Bot 启动中...");
        await EchoCommands(false, token); // 禁用命令回显
    }

    public override async Task MainLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            // 点击 A 键
            await Click(SwitchButton.A, 1000, token);
            
            // 读取内存
            var data = await SwitchConnection.ReadBytesAsync(0x2000, 4, token);
            
            Log($"读取到数据: {BitConverter.ToUInt32(data)}");
            
            await Task.Delay(5000, token);
        }
    }

    public override string GetSummary() => "我的自定义 Bot";
    public override void SoftStop() { }
    public override Task HardStop() => Task.CompletedTask;
}

// 配置类
public class MyBotConfig : SwitchConnectionConfig, IConsoleBotManaged<IConsoleConnection, IConsoleConnectionAsync>
{
    // 实现接口成员...
}
```

---

## 连接接口

### IConsoleConnectionAsync
基础异步连接接口，所有异步连接类型的基类。

#### 方法

##### `Task SendAsync(byte[] buffer, CancellationToken token)`
发送字节数组到设备。

**参数:**
- `buffer`: 要发送的字节数组
- `token`: 取消令牌

**示例:**
```csharp
var command = SwitchCommand.Click(SwitchButton.A);
await connection.SendAsync(command, token);
```

##### `Task<int> SendAsync(byte[] buffer, int offset, int count, CancellationToken token)`
发送字节数组的指定部分到设备。

**参数:**
- `buffer`: 字节数组
- `offset`: 起始偏移量
- `count`: 要发送的字节数
- `token`: 取消令牌

##### `Task<byte[]> ReadBytesAsync(uint offset, int length, CancellationToken token)`
从堆内存读取字节。

**参数:**
- `offset`: 堆偏移量（相对于堆基址）
- `length`: 读取字节数
- `token`: 取消令牌

**返回:** 读取的字节数组

**示例:**
```csharp
// 从堆偏移 0x1000 读取 100 字节
byte[] data = await connection.ReadBytesAsync(0x1000, 100, token);
```

### ISwitchConnectionAsync
Switch 特定的异步连接接口，继承自 `IConsoleConnectionAsync`。

#### 内存读取方法

##### `Task<byte[]> ReadBytesMainAsync(ulong offset, int length, CancellationToken token)`
从主 NSO 区域读取字节。

**参数:**
- `offset`: 主 NSO 偏移量
- `length`: 读取字节数
- `token`: 取消令牌

**示例:**
```csharp
// 从主 NSO 偏移 0x2000000 读取 50 字节
byte[] data = await connection.ReadBytesMainAsync(0x2000000, 50, token);
```

##### `Task<byte[]> ReadBytesAbsoluteAsync(ulong offset, int length, CancellationToken token)`
从绝对地址读取字节。

**参数:**
- `offset`: 绝对内存地址
- `length`: 读取字节数
- `token`: 取消令牌

**示例:**
```csharp
// 从绝对地址 0x7100000000 读取数据
byte[] data = await connection.ReadBytesAbsoluteAsync(0x7100000000, 100, token);
```

##### `Task<byte[]> ReadBytesMultiAsync(IReadOnlyDictionary<ulong, int> offsetSize, CancellationToken token)`
批量读取多个堆偏移量的数据。

**参数:**
- `offsetSize`: 偏移量到长度的字典映射
- `token`: 取消令牌

**返回:** 所有读取数据的串联数组

**示例:**
```csharp
var offsetSizes = new Dictionary<ulong, int>
{
    { 0x1000, 10 },  // 从 0x1000 读取 10 字节
    { 0x2000, 20 },  // 从 0x2000 读取 20 字节
    { 0x3000, 30 }   // 从 0x3000 读取 30 字节
};

// 一次性读取所有位置，返回 60 字节（10+20+30）
byte[] allData = await connection.ReadBytesMultiAsync(offsetSizes, token);
```

##### `Task<byte[]> ReadBytesAbsoluteMultiAsync(IReadOnlyDictionary<ulong, int> offsetSize, CancellationToken token)`
批量读取多个绝对地址的数据。

##### `Task<byte[]> ReadBytesMainMultiAsync(IReadOnlyDictionary<ulong, int> offsetSize, CancellationToken token)`
批量读取多个主 NSO 偏移量的数据。

#### 内存写入方法

##### `Task WriteBytesMainAsync(byte[] data, ulong offset, CancellationToken token)`
向主 NSO 区域写入字节。

**示例:**
```csharp
byte[] newData = new byte[] { 0x01, 0x02, 0x03, 0x04 };
await connection.WriteBytesMainAsync(newData, 0x2000000, token);
```

##### `Task WriteBytesAbsoluteAsync(byte[] data, ulong offset, CancellationToken token)`
向绝对地址写入字节。

#### 系统信息方法

##### `Task<ulong> GetMainNsoBaseAsync(CancellationToken token)`
获取主 NSO 模块的基地址。

**返回:** 主 NSO 基地址

**示例:**
```csharp
ulong mainBase = await connection.GetMainNsoBaseAsync(token);
Console.WriteLine($"主 NSO 基址: 0x{mainBase:X16}");
```

##### `Task<ulong> GetHeapBaseAsync(CancellationToken token)`
获取堆内存区域的基地址。

**示例:**
```csharp
ulong heapBase = await connection.GetHeapBaseAsync(token);
Console.WriteLine($"堆基址: 0x{heapBase:X16}");
```

##### `Task<string> GetTitleID(CancellationToken token)`
获取当前运行游戏的 Title ID。

**示例:**
```csharp
string titleId = await connection.GetTitleID(token);
Console.WriteLine($"Title ID: {titleId}");
```

##### `Task<string> GetBotbaseVersion(CancellationToken token)`
获取 sys-botbase 或 usb-botbase 的版本。

**示例:**
```csharp
string version = await connection.GetBotbaseVersion(token);
Console.WriteLine($"Botbase 版本: {version}");
```

##### `Task<string> GetGameInfo(string info, CancellationToken token)`
获取游戏应用程序的详细信息。

**参数:**
- `info`: 信息类型（"icon", "version", "rating", "author", "name"）

**示例:**
```csharp
string gameName = await connection.GetGameInfo("name", token);
string gameVersion = await connection.GetGameInfo("version", token);
Console.WriteLine($"{gameName} v{gameVersion}");
```

##### `Task<bool> IsProgramRunning(ulong pid, CancellationToken token)`
检查指定进程 ID 的程序是否正在运行。

**参数:**
- `pid`: 进程 ID

**返回:** 如果程序正在运行返回 true

---

## 控制器命令

### SwitchCommand 类
静态工具类，用于编码发送到 Switch 的命令。

#### 按钮命令

##### `Click(SwitchButton button, bool crlf = true)`
点击按钮（按下并释放 50ms）。

**参数:**
- `button`: 要点击的按钮
- `crlf`: 是否添加行终止符（WiFi 使用，USB 忽略）

**返回:** 编码的命令字节数组

**示例:**
```csharp
// 点击 A 键
var cmd = SwitchCommand.Click(SwitchButton.A);
await connection.SendAsync(cmd, token);

// 点击 HOME 键
var homeCmd = SwitchCommand.Click(SwitchButton.HOME);
await connection.SendAsync(homeCmd, token);
```

##### `Hold(SwitchButton button, bool crlf = true)`
按住按钮（不释放）。

**示例:**
```csharp
// 按住 B 键
var cmd = SwitchCommand.Hold(SwitchButton.B);
await connection.SendAsync(cmd, token);
await Task.Delay(2000); // 保持 2 秒
```

##### `Release(SwitchButton button, bool crlf = true)`
释放已按住的按钮。

**示例:**
```csharp
// 释放 B 键
var cmd = SwitchCommand.Release(SwitchButton.B);
await connection.SendAsync(cmd, token);
```

#### 摇杆命令

##### `SetStick(SwitchStick stick, short x, short y, bool crlf = true)`
设置摇杆位置。

**参数:**
- `stick`: 摇杆类型（LEFT 或 RIGHT）
- `x`: X 轴位置（-32768 到 32767）
- `y`: Y 轴位置（-32768 到 32767）
- `crlf`: 是否添加行终止符

**示例:**
```csharp
// 左摇杆向上推到底
var cmd = SwitchCommand.SetStick(SwitchStick.LEFT, 0, 32767);
await connection.SendAsync(cmd, token);

// 右摇杆向右推
var cmd2 = SwitchCommand.SetStick(SwitchStick.RIGHT, 20000, 0);
await connection.SendAsync(cmd2, token);

// 重置摇杆到中心
var resetCmd = SwitchCommand.SetStick(SwitchStick.LEFT, 0, 0);
await connection.SendAsync(resetCmd, token);
```

##### `ResetStick(SwitchStick stick, bool crlf = true)`
重置摇杆到中心位置 (0, 0)。

#### 键盘命令

##### `TypeKey(HidKeyboardKey key, bool crlf = true)`
输入单个键盘按键。

**示例:**
```csharp
// 输入字母 A
var cmd = SwitchCommand.TypeKey(HidKeyboardKey.A);
await connection.SendAsync(cmd, token);
```

##### `TypeMultipleKeys(IEnumerable<HidKeyboardKey> keys, bool crlf = true)`
输入多个键盘按键。

**示例:**
```csharp
// 输入 "HELLO"
var keys = new[] 
{ 
    HidKeyboardKey.H, 
    HidKeyboardKey.E, 
    HidKeyboardKey.L, 
    HidKeyboardKey.L, 
    HidKeyboardKey.O 
};
var cmd = SwitchCommand.TypeMultipleKeys(keys);
await connection.SendAsync(cmd, token);
```

#### 内存命令

##### `Peek(uint offset, int count, bool crlf = true)`
读取堆内存。

**示例:**
```csharp
var cmd = SwitchCommand.Peek(0x1000, 100);
await connection.SendAsync(cmd, token);
```

##### `Poke(uint offset, ReadOnlySpan<byte> data, bool crlf = true)`
写入堆内存。

**示例:**
```csharp
byte[] data = new byte[] { 0xFF, 0xEE, 0xDD, 0xCC };
var cmd = SwitchCommand.Poke(0x1000, data);
await connection.SendAsync(cmd, token);
```

##### `PeekAbsolute(ulong offset, int count, bool crlf = true)`
读取绝对地址内存。

##### `PokeAbsolute(ulong offset, ReadOnlySpan<byte> data, bool crlf = true)`
写入绝对地址内存。

##### `PeekMain(ulong offset, int count, bool crlf = true)`
读取主 NSO 内存。

##### `PokeMain(ulong offset, ReadOnlySpan<byte> data, bool crlf = true)`
写入主 NSO 内存。

##### `PeekMulti(IReadOnlyDictionary<ulong, int> offsetSizeDictionary, bool crlf = true)`
批量读取堆内存多个位置。

##### `PeekAbsoluteMulti(IReadOnlyDictionary<ulong, int> offsetSizeDictionary, bool crlf = true)`
批量读取绝对地址多个位置。

##### `PeekMainMulti(IReadOnlyDictionary<ulong, int> offsetSizeDictionary, bool crlf = true)`
批量读取主 NSO 多个位置。

#### 系统命令

##### `GetMainNsoBase(bool crlf = true)`
获取主 NSO 基址命令。

##### `GetHeapBase(bool crlf = true)`
获取堆基址命令。

##### `GetTitleID(bool crlf = true)`
获取 Title ID 命令。

##### `GetBuildID(bool crlf = true)`
获取 Build ID 命令。

##### `GetBotbaseVersion(bool crlf = true)`
获取 Botbase 版本命令。

##### `GetGameInfo(ReadOnlySpan<char> info, bool crlf = true)`
获取游戏信息命令。

##### `SetScreen(ScreenState state, bool crlf = true)`
设置屏幕开关状态。

**示例:**
```csharp
// 关闭屏幕省电
var cmd = SwitchCommand.SetScreen(ScreenState.Off);
await connection.SendAsync(cmd, token);

// 打开屏幕
var cmd2 = SwitchCommand.SetScreen(ScreenState.On);
await connection.SendAsync(cmd2, token);
```

##### `DetachController(bool crlf = true)`
移除虚拟控制器，允许手动控制。

**示例:**
```csharp
var cmd = SwitchCommand.DetachController();
await connection.SendAsync(cmd, token);
```

##### `Configure(SwitchConfigureParameter p, int ms, bool crlf = true)`
配置 sys-botbase 参数。

**参数:**
- `p`: 配置参数类型
- `ms`: 值（通常是毫秒）

**示例:**
```csharp
// 设置主循环睡眠时间为 100ms
var cmd = SwitchCommand.Configure(SwitchConfigureParameter.mainLoopSleepTime, 100);
await connection.SendAsync(cmd, token);

// 启用命令回显
var echoCmd = SwitchCommand.Configure(SwitchConfigureParameter.echoCommands, 1);
await connection.SendAsync(echoCmd, token);
```

##### `IsProgramRunning(ulong pid, bool crlf = true)`
检查程序是否运行命令。

---

## 内存操作

### 地址类型

SysBot.Base 支持三种内存地址类型：

1. **堆地址 (Heap)**: 相对于堆基址的偏移
2. **主地址 (Main)**: 相对于主 NSO 基址的偏移
3. **绝对地址 (Absolute)**: 完整的内存地址

### 单次读写操作

#### 读取堆内存
```csharp
// 从堆偏移 0x1000 读取 4 字节
byte[] data = await connection.ReadBytesAsync(0x1000, 4, token);
uint value = BitConverter.ToUInt32(data, 0);
```

#### 读取主 NSO 内存
```csharp
// 从主 NSO 偏移 0x2000000 读取 8 字节
byte[] data = await connection.ReadBytesMainAsync(0x2000000, 8, token);
ulong value = BitConverter.ToUInt64(data, 0);
```

#### 读取绝对地址
```csharp
// 从绝对地址读取
byte[] data = await connection.ReadBytesAbsoluteAsync(0x7100000000, 100, token);
```

#### 写入内存
```csharp
// 写入 uint 值到堆
uint newValue = 12345;
byte[] data = BitConverter.GetBytes(newValue);
await connection.WriteBytesAsync(data, 0x1000, token);

// 写入到主 NSO
byte[] mainData = new byte[] { 0x01, 0x02, 0x03, 0x04 };
await connection.WriteBytesMainAsync(mainData, 0x2000000, token);

// 写入到绝对地址
byte[] absData = new byte[] { 0xFF, 0xFF };
await connection.WriteBytesAbsoluteAsync(absData, 0x7100000000, token);
```

### 批量读写操作

批量操作可以显著减少网络往返次数，提高效率。

#### 批量读取
```csharp
// 定义多个要读取的位置
var offsetSizes = new Dictionary<ulong, int>
{
    { 0x1000, 4 },   // 读取玩家生命值 (4 字节)
    { 0x1010, 4 },   // 读取玩家魔法值 (4 字节)
    { 0x1020, 8 },   // 读取玩家经验值 (8 字节)
    { 0x2000, 100 }  // 读取背包数据 (100 字节)
};

// 一次性读取所有数据（返回 116 字节）
byte[] allData = await connection.ReadBytesMultiAsync(offsetSizes, token);

// 解析数据
int health = BitConverter.ToInt32(allData, 0);        // 偏移 0
int mana = BitConverter.ToInt32(allData, 4);          // 偏移 4
long experience = BitConverter.ToInt64(allData, 8);   // 偏移 8
byte[] inventory = new byte[100];
Array.Copy(allData, 16, inventory, 0, 100);           // 偏移 16
```

### 实用辅助方法

#### 读取并转换为特定类型
```csharp
// 读取 uint
public static async Task<uint> ReadUInt32Async(
    this ISwitchConnectionAsync connection, 
    uint offset, 
    CancellationToken token)
{
    var data = await connection.ReadBytesAsync(offset, 4, token);
    return BitConverter.ToUInt32(data, 0);
}

// 使用
uint health = await connection.ReadUInt32Async(0x1000, token);
```

#### 写入特定类型
```csharp
// 写入 uint
public static async Task WriteUInt32Async(
    this ISwitchConnectionAsync connection, 
    uint offset, 
    uint value, 
    CancellationToken token)
{
    var data = BitConverter.GetBytes(value);
    await connection.WriteBytesAsync(data, offset, token);
}

// 使用
await connection.WriteUInt32Async(0x1000, 9999, token);
```

---

## 指针操作

### 指针链概念

指针链是一系列的内存地址跳转，用于访问动态分配的数据结构。

**示例结构:**
```
堆基址 + 0x1000 → 地址A
地址A + 0x20    → 地址B
地址B + 0x10    → 最终数据
```

### 指针读取

##### `PointerPeek(int size, IEnumerable<long> jumps, CancellationToken token)`
跟随指针链并读取最终地址的数据。

**参数:**
- `size`: 要读取的字节数
- `jumps`: 指针跳转序列（第一个是基址偏移，后续是每次跳转的偏移）
- `token`: 取消令牌

**示例:**
```csharp
// 指针链: [堆基址 + 0x1000] + 0x20 + 0x10
var jumps = new long[] { 0x1000, 0x20, 0x10 };

// 读取指针链末端的 4 字节
byte[] data = await connection.PointerPeek(4, jumps, token);
uint value = BitConverter.ToUInt32(data, 0);
Console.WriteLine($"指针值: {value}");
```

**复杂示例:**
```csharp
// 读取玩家对象的嵌套属性
// PlayerManager + 0x18 → Player对象
// Player对象 + 0x28 → Stats对象
// Stats对象 + 0x10 → Health值

var jumps = new long[] { 0x4000000, 0x18, 0x28, 0x10 };
byte[] healthData = await connection.PointerPeek(4, jumps, token);
int health = BitConverter.ToInt32(healthData, 0);
```

### 指针写入

##### `PointerPoke(byte[] data, IEnumerable<long> jumps, CancellationToken token)`
跟随指针链并写入数据到最终地址。

**示例:**
```csharp
var jumps = new long[] { 0x1000, 0x20, 0x10 };
byte[] newData = BitConverter.GetBytes(9999);
await connection.PointerPoke(newData, jumps, token);
```

### 指针解析

##### `PointerAll(IEnumerable<long> jumps, CancellationToken token)`
解析指针链并返回最终的绝对地址。

**返回:** 最终解析的绝对内存地址

**示例:**
```csharp
var jumps = new long[] { 0x1000, 0x20, 0x10 };
ulong finalAddress = await connection.PointerAll(jumps, token);
Console.WriteLine($"最终地址: 0x{finalAddress:X16}");

// 现在可以使用绝对地址直接读写
byte[] data = await connection.ReadBytesAbsoluteAsync(finalAddress, 100, token);
```

##### `PointerRelative(IEnumerable<long> jumps, CancellationToken token)`
解析指针链并返回相对于堆基址的偏移。

**返回:** 相对于堆基址的偏移量

**示例:**
```csharp
var jumps = new long[] { 0x1000, 0x20, 0x10 };
ulong relativeOffset = await connection.PointerRelative(jumps, token);
Console.WriteLine($"堆相对偏移: 0x{relativeOffset:X}");
```

### 指针调试技巧

```csharp
// 调试指针链每一步
public static async Task DebugPointerChain(
    ISwitchConnectionAsync connection,
    IEnumerable<long> jumps,
    CancellationToken token)
{
    var jumpList = jumps.ToList();
    Console.WriteLine($"调试指针链: {string.Join(" → ", jumpList.Select(j => $"0x{j:X}"))}");
    
    ulong currentAddress = await connection.GetHeapBaseAsync(token);
    Console.WriteLine($"堆基址: 0x{currentAddress:X16}");
    
    for (int i = 0; i < jumpList.Count; i++)
    {
        currentAddress += (ulong)jumpList[i];
        Console.WriteLine($"  步骤 {i + 1}: + 0x{jumpList[i]:X} = 0x{currentAddress:X16}");
        
        if (i < jumpList.Count - 1)
        {
            // 读取下一个地址
            byte[] nextAddrData = await connection.ReadBytesAbsoluteAsync(currentAddress, 8, token);
            currentAddress = BitConverter.ToUInt64(nextAddrData, 0);
            Console.WriteLine($"           读取到地址: 0x{currentAddress:X16}");
        }
    }
    
    Console.WriteLine($"最终地址: 0x{currentAddress:X16}");
}
```

---

## Bot 管理

### RoutineExecutor 基类

所有 Bot 的基类，提供执行框架。

#### 核心方法

##### `abstract Task InitialStartup(CancellationToken token)`
Bot 启动时执行一次的初始化逻辑。

**用途:**
- 连接到设备
- 配置参数
- 初始化状态

##### `abstract Task MainLoop(CancellationToken token)`
Bot 的主循环逻辑。

**用途:**
- 核心 Bot 逻辑
- 循环执行任务

##### `abstract string GetSummary()`
返回 Bot 的摘要信息。

##### `abstract void SoftStop()`
优雅停止 Bot（保存状态）。

##### `abstract Task HardStop()`
强制停止 Bot。

### SwitchRoutineExecutor

Switch 特定的执行器基类，提供常用的控制器和内存操作。

#### 便捷方法

##### `Task Click(SwitchButton b, int delay, CancellationToken token)`
点击按钮并延迟。

**参数:**
- `b`: 要点击的按钮
- `delay`: 点击后延迟的毫秒数
- `token`: 取消令牌

**示例:**
```csharp
// 点击 A 键，延迟 1 秒
await Click(SwitchButton.A, 1000, token);

// 快速连续点击
await Click(SwitchButton.B, 100, token);
await Click(SwitchButton.B, 100, token);
await Click(SwitchButton.B, 100, token);
```

##### `Task PressAndHold(SwitchButton b, int hold, int delay, CancellationToken token)`
按住按钮一段时间后释放。

**参数:**
- `b`: 要按住的按钮
- `hold`: 按住的毫秒数
- `delay`: 释放后延迟的毫秒数

**示例:**
```csharp
// 按住 B 键 2 秒，然后延迟 500ms
await PressAndHold(SwitchButton.B, 2000, 500, token);
```

##### `Task SetStick(SwitchStick stick, short x, short y, int delay, CancellationToken token)`
设置摇杆位置并延迟。

**示例:**
```csharp
// 左摇杆向上推 1 秒
await SetStick(SwitchStick.LEFT, 0, 30000, 1000, token);

// 重置摇杆
await SetStick(SwitchStick.LEFT, 0, 0, 100, token);
```

##### `Task DaisyChainCommands(int delay, IEnumerable<SwitchButton> buttons, CancellationToken token)`
菊花链式执行一系列按钮命令。

**参数:**
- `delay`: 命令之间的延迟
- `buttons`: 按钮序列
- `token`: 取消令牌

**示例:**
```csharp
// 输入密码序列: A → B → A → B → UP → DOWN
var sequence = new[] 
{ 
    SwitchButton.A, 
    SwitchButton.B, 
    SwitchButton.A, 
    SwitchButton.B,
    SwitchButton.DUP,
    SwitchButton.DDOWN
};
await DaisyChainCommands(200, sequence, token);
```

##### `Task<bool> ReadUntilChanged(ulong offset, byte[] comparison, int waitms, int waitInterval, bool match, bool absolute, CancellationToken token)`
轮询读取内存，直到值改变或超时。

**参数:**
- `offset`: 内存偏移量
- `comparison`: 比较值
- `waitms`: 最大等待毫秒数
- `waitInterval`: 轮询间隔
- `match`: true=等待匹配，false=等待不匹配
- `absolute`: 是否使用绝对地址
- `token`: 取消令牌

**返回:** 如果在超时前达到条件返回 true

**示例:**
```csharp
// 等待战斗状态改变（最多等 30 秒）
byte[] notInBattle = new byte[] { 0x00 };
bool changed = await ReadUntilChanged(
    0x5000,           // 战斗标志偏移
    notInBattle,      // 期望值
    30000,            // 等待 30 秒
    500,              // 每 500ms 检查一次
    true,             // 等待匹配
    false,            // 使用堆地址
    token
);

if (changed)
    Log("战斗已结束");
else
    Log("超时：仍在战斗中");
```

##### `Task DetachController(CancellationToken token)`
分离虚拟控制器。

##### `Task SetScreen(ScreenState state, CancellationToken token)`
设置屏幕状态。

##### `Task EchoCommands(bool value, CancellationToken token)`
启用/禁用命令回显。

### BotRunner

Bot 运行器，管理多个 Bot 的生命周期。

#### 基本用法

```csharp
// 创建运行器
var runner = new BotRunner<MyBotConfig>();

// 创建并添加 Bot
var config1 = new MyBotConfig { IP = "192.168.1.100", Protocol = SwitchProtocol.WiFi };
var bot1 = new MyBot(config1);
runner.Add(bot1);

var config2 = new MyBotConfig { IP = "192.168.1.101", Protocol = SwitchProtocol.WiFi };
var bot2 = new MyBot(config2);
runner.Add(bot2);

// 启动所有 Bot
runner.StartAll();

// 检查运行状态
if (runner.IsRunning)
    Console.WriteLine("Bot 正在运行");

// 暂停所有 Bot
runner.PauseAll();

// 恢复所有 Bot
runner.ResumeAll();

// 停止所有 Bot
runner.StopAll();
```

#### Bot 管理方法

##### `void Add(RoutineExecutor<T> bot)`
添加 Bot 到运行器。

##### `bool Remove(IConsoleBotConfig cfg, bool callStop)`
移除 Bot。

**参数:**
- `cfg`: Bot 配置
- `callStop`: 是否在移除前停止

##### `void StartAll()`
启动所有 Bot。

##### `void StopAll()`
停止所有 Bot。

##### `void PauseAll()`
暂停所有 Bot。

##### `void ResumeAll()`
恢复所有 Bot。

##### `BotSource<T>? GetBot(string ip)`
通过 IP 地址获取 Bot。

**示例:**
```csharp
var bot = runner.GetBot("192.168.1.100");
if (bot != null)
{
    bot.Start();
    Console.WriteLine($"Bot 状态: {bot.Bot.GetSummary()}");
}
```

### BotSource

Bot 源，包装单个 Bot 的生命周期控制。

#### 属性

- `RoutineExecutor<T> Bot`: Bot 实例
- `bool IsRunning`: 是否正在运行
- `bool IsPaused`: 是否已暂停

#### 方法

- `void Start()`: 启动 Bot
- `void Stop()`: 停止 Bot
- `void Pause()`: 暂停 Bot
- `void Resume()`: 恢复 Bot

---

## 日志系统

### LogUtil 核心日志工具

#### 基本日志方法

##### `static void LogInfo(string message, string identity)`
记录信息日志。

**参数:**
- `message`: 日志消息
- `identity`: 日志来源标识

**示例:**
```csharp
LogUtil.LogInfo("Bot 启动成功", "MyBot");
LogUtil.LogInfo($"连接到 {ip}", "Connection");
```

##### `static void LogError(string message, string identity)`
记录错误日志。

**示例:**
```csharp
LogUtil.LogError("连接失败", "MyBot");
LogUtil.LogError($"无法读取内存 0x{offset:X}", "Memory");
```

##### `static void LogSafe(Exception ex, string identity)`
安全地记录异常（不会抛出）。

**示例:**
```csharp
try
{
    await connection.Connect();
}
catch (Exception ex)
{
    LogUtil.LogSafe(ex, "MyBot");
    // 继续执行或重试
}
```

### 日志转发器

日志可以转发到多个目标。

#### ILogForwarder 接口

```csharp
public interface ILogForwarder
{
    void Forward(string message, string identity);
}
```

#### ConsoleForwarder

内置的控制台转发器。

**使用:**
```csharp
// 添加控制台转发
LogUtil.Forwarders.Add(ConsoleForwarder.Instance);

// 现在所有日志都会输出到控制台
LogUtil.LogInfo("测试消息", "Test");
// 输出: [HH:mm:ss] Test: 测试消息
```

#### 自定义转发器

```csharp
public class FileLogForwarder : ILogForwarder
{
    private readonly string _logFile;
    
    public FileLogForwarder(string logFile)
    {
        _logFile = logFile;
    }
    
    public void Forward(string message, string identity)
    {
        var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{identity}] {message}\n";
        File.AppendAllText(_logFile, logEntry);
    }
}

// 使用
LogUtil.Forwarders.Add(new FileLogForwarder("mybot.log"));
```

#### Discord 转发器示例

```csharp
public class DiscordLogForwarder : ILogForwarder
{
    private readonly IMessageChannel _channel;
    
    public DiscordLogForwarder(IMessageChannel channel)
    {
        _channel = channel;
    }
    
    public void Forward(string message, string identity)
    {
        _ = _channel.SendMessageAsync($"**[{identity}]** {message}");
    }
}

// 使用
LogUtil.Forwarders.Add(new DiscordLogForwarder(discordChannel));
```

### RecordUtil 类型记录

用于记录特定类型的数据到独立文件。

**使用:**
```csharp
// 记录交易数据
RecordUtil<TradeData>.Record($"交易完成: {trade}");
// 写入到 records/TradeData.txt

// 记录遭遇数据
RecordUtil<EncounterData>.Record($"遇到: {pokemon.Species}");
// 写入到 records/EncounterData.txt
```

### EchoUtil 回显工具

用于重要消息的回显。

**使用:**
```csharp
public class MyEchoUtil
{
    public static Action<string> Echo = message => 
    {
        Console.WriteLine($"*** {message} ***");
        LogUtil.LogInfo(message, "Echo");
    };
}

// 使用
MyEchoUtil.Echo("重要事件发生！");
```

### 日志配置

#### LogConfig 类

```csharp
public static class LogConfig
{
    // 最大归档文件数（默认 14）
    public static int MaxArchiveFiles { get; set; } = 14;
    
    // 启用/禁用日志
    public static bool LoggingEnabled { get; set; } = true;
}
```

**配置示例:**
```csharp
// 保留 30 天的日志
LogConfig.MaxArchiveFiles = 30;

// 在生产环境禁用详细日志
LogConfig.LoggingEnabled = false;
```

---

## 同步机制

### BotSynchronizer

用于协调多个 Bot 在同步点等待。

#### 创建同步器

```csharp
public class MySyncSettings : ISynchronizationSetting
{
    public BotSyncOption SynchronizeBots { get; set; } = BotSyncOption.LocalSync;
    public int SynchronizeDelayBarrier { get; set; } = 100;
    public double SynchronizeTimeout { get; set; } = 30.0;
}

var settings = new MySyncSettings();
var synchronizer = new BotSynchronizer(settings);
```

#### 使用同步点

```csharp
public class SyncedBot : SwitchRoutineExecutor<MyBotConfig>
{
    private readonly BotSynchronizer _sync;
    
    public SyncedBot(MyBotConfig config, BotSynchronizer sync) : base(config)
    {
        _sync = sync;
    }
    
    public override async Task MainLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            // 执行第一部分工作
            await Click(SwitchButton.A, 1000, token);
            
            // 等待所有 Bot 到达此同步点
            _sync.Barrier.SignalAndWait(token);
            
            // 所有 Bot 都到达后继续
            await Click(SwitchButton.B, 1000, token);
            
            // 下一个同步点
            _sync.Barrier.SignalAndWait(token);
        }
    }
}
```

#### 同步点释放动作

```csharp
// 添加在所有 Bot 同步后执行的动作
synchronizer.BarrierReleasingActions.Add(() =>
{
    LogUtil.LogInfo("所有 Bot 已同步", "Synchronizer");
    // 执行其他操作...
});

synchronizer.BarrierReleasingActions.Add(() =>
{
    // 发送通知
    SendDiscordNotification("同步点已通过");
});
```

#### 同步选项

```csharp
public enum BotSyncOption
{
    NoSync,       // 不同步，Bot 独立运行
    LocalSync     // 本地同步，使用 Barrier 协调
}
```

#### 多 Bot 同步示例

```csharp
public class MultiBot Example
{
    public static async Task RunSynchronizedBots()
    {
        // 创建同步设置
        var syncSettings = new MySyncSettings
        {
            SynchronizeBots = BotSyncOption.LocalSync,
            SynchronizeDelayBarrier = 500,  // 同步后延迟 500ms
            SynchronizeTimeout = 60.0        // 60 秒超时
        };
        
        var synchronizer = new BotSynchronizer(syncSettings);
        
        // 添加 4 个 Bot 到 Barrier
        synchronizer.Barrier.AddParticipants(4);
        
        // 创建 4 个同步的 Bot
        var bots = new List<Task>();
        for (int i = 0; i < 4; i++)
        {
            var config = new MyBotConfig { IP = $"192.168.1.{100 + i}" };
            var bot = new SyncedBot(config, synchronizer);
            bots.Add(bot.RunAsync(CancellationToken.None));
        }
        
        // 等待所有 Bot 完成
        await Task.WhenAll(bots);
    }
}
```

---

## 实用示例

### 示例 1: 自动钓鱼 Bot

```csharp
public class FishingBot : SwitchRoutineExecutor<MyBotConfig>
{
    private int _fishCaught = 0;
    
    public FishingBot(MyBotConfig config) : base(config) { }
    
    public override async Task InitialStartup(CancellationToken token)
    {
        Log("钓鱼 Bot 启动");
        await EchoCommands(false, token);
    }
    
    public override async Task MainLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            // 抛竿
            await Click(SwitchButton.A, 2000, token);
            Log("抛竿...");
            
            // 等待鱼上钩（检测特定内存值变化）
            byte[] waitingBite = new byte[] { 0x00 };
            bool hasBite = await ReadUntilChanged(
                0x8000,     // 钓鱼状态偏移
                waitingBite,
                30000,      // 最多等 30 秒
                100,        // 每 100ms 检查一次
                false,      // 等待值改变
                false,
                token
            );
            
            if (!hasBite)
            {
                Log("超时，重新抛竿");
                continue;
            }
            
            Log("鱼咬钩了！");
            
            // 收竿
            await PressAndHold(SwitchButton.A, 3000, 1000, token);
            
            _fishCaught++;
            Log($"成功钓到鱼！总数: {_fishCaught}");
            
            // 处理对话
            for (int i = 0; i < 5; i++)
                await Click(SwitchButton.B, 500, token);
            
            await Task.Delay(2000, token);
        }
    }
    
    public override string GetSummary() => $"钓鱼 Bot - 已钓 {_fishCaught} 条鱼";
    public override void SoftStop() { }
    public override Task HardStop() => Task.CompletedTask;
}
```

### 示例 2: 物品收集 Bot

```csharp
public class ItemCollectorBot : SwitchRoutineExecutor<MyBotConfig>
{
    private readonly uint _itemCountOffset = 0x3000;
    private readonly uint _targetItem = 0x3010;
    private int _itemsCollected = 0;
    
    public ItemCollectorBot(MyBotConfig config) : base(config) { }
    
    public override async Task InitialStartup(CancellationToken token)
    {
        Log("物品收集 Bot 启动");
        await EchoCommands(false, token);
    }
    
    public override async Task MainLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            // 读取当前物品数量
            byte[] countData = await SwitchConnection.ReadBytesAsync(_itemCountOffset, 4, token);
            uint currentCount = BitConverter.ToUInt32(countData, 0);
            
            Log($"当前物品数: {currentCount}");
            
            // 移动到物品位置
            await MoveToItemLocation(token);
            
            // 收集物品
            await Click(SwitchButton.A, 2000, token);
            
            // 确认收集
            await Click(SwitchButton.A, 1000, token);
            
            // 检查是否收集成功
            byte[] newCountData = await SwitchConnection.ReadBytesAsync(_itemCountOffset, 4, token);
            uint newCount = BitConverter.ToUInt32(newCountData, 0);
            
            if (newCount > currentCount)
            {
                _itemsCollected++;
                Log($"成功收集物品！总数: {_itemsCollected}");
            }
            
            // 返回起点
            await ReturnToStart(token);
            
            await Task.Delay(5000, token);
        }
    }
    
    private async Task MoveToItemLocation(CancellationToken token)
    {
        // 向右移动 3 秒
        await SetStick(SwitchStick.LEFT, 30000, 0, 3000, token);
        await SetStick(SwitchStick.LEFT, 0, 0, 500, token);
    }
    
    private async Task ReturnToStart(CancellationToken token)
    {
        // 向左移动 3 秒
        await SetStick(SwitchStick.LEFT, -30000, 0, 3000, token);
        await SetStick(SwitchStick.LEFT, 0, 0, 500, token);
    }
    
    public override string GetSummary() => $"物品收集 Bot - 已收集 {_itemsCollected} 个";
    public override void SoftStop() { }
    public override Task HardStop() => Task.CompletedTask;
}
```

### 示例 3: 多Bot 协作战斗

```csharp
public class CoopBattleBot : SwitchRoutineExecutor<MyBotConfig>
{
    private readonly BotSynchronizer _sync;
    private readonly int _botIndex;
    
    public CoopBattleBot(MyBotConfig config, BotSynchronizer sync, int botIndex) 
        : base(config)
    {
        _sync = sync;
        _botIndex = botIndex;
    }
    
    public override async Task MainLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            Log($"Bot {_botIndex} 准备战斗");
            
            // 所有 Bot 同时进入战斗
            _sync.Barrier.SignalAndWait(token);
            await Click(SwitchButton.A, 2000, token);
            
            // 等待战斗开始
            await Task.Delay(3000, token);
            
            // 根据 Bot 索引选择不同的攻击
            switch (_botIndex)
            {
                case 0:
                    await SelectMove1(token);
                    break;
                case 1:
                    await SelectMove2(token);
                    break;
                case 2:
                    await SelectMove3(token);
                    break;
                case 3:
                    await SelectMove4(token);
                    break;
            }
            
            Log($"Bot {_botIndex} 已选择招式");
            
            // 所有 Bot 同时确认招式
            _sync.Barrier.SignalAndWait(token);
            await Click(SwitchButton.A, 1000, token);
            
            // 等待战斗结束
            byte[] inBattle = new byte[] { 0x01 };
            await ReadUntilChanged(0x9000, inBattle, 60000, 500, false, false, token);
            
            Log($"Bot {_botIndex} 战斗结束");
            
            // 所有 Bot 同时收集奖励
            _sync.Barrier.SignalAndWait(token);
            await CollectRewards(token);
            
            await Task.Delay(5000, token);
        }
    }
    
    private async Task SelectMove1(CancellationToken token)
    {
        await Click(SwitchButton.A, 1000, token);
    }
    
    private async Task SelectMove2(CancellationToken token)
    {
        await Click(SwitchButton.DDOWN, 500, token);
        await Click(SwitchButton.A, 1000, token);
    }
    
    private async Task SelectMove3(CancellationToken token)
    {
        await Click(SwitchButton.DRIGHT, 500, token);
        await Click(SwitchButton.A, 1000, token);
    }
    
    private async Task SelectMove4(CancellationToken token)
    {
        await Click(SwitchButton.DDOWN, 500, token);
        await Click(SwitchButton.DRIGHT, 500, token);
        await Click(SwitchButton.A, 1000, token);
    }
    
    private async Task CollectRewards(CancellationToken token)
    {
        for (int i = 0; i < 10; i++)
            await Click(SwitchButton.A, 500, token);
    }
    
    public override string GetSummary() => $"协作战斗 Bot #{_botIndex}";
}
```

### 示例 4: 指针追踪器

```csharp
public class PointerTrackerBot : SwitchRoutineExecutor<MyBotConfig>
{
    // 玩家数据指针链
    private readonly long[] _playerHealthPointer = { 0x4200000, 0x18, 0x10, 0x28 };
    private readonly long[] _playerManaPointer = { 0x4200000, 0x18, 0x10, 0x30 };
    
    public override async Task MainLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            // 读取玩家生命值
            byte[] healthData = await SwitchConnection.PointerPeek(4, _playerHealthPointer, token);
            int health = BitConverter.ToInt32(healthData, 0);
            
            // 读取玩家魔法值
            byte[] manaData = await SwitchConnection.PointerPeek(4, _playerManaPointer, token);
            int mana = BitConverter.ToInt32(manaData, 0);
            
            Log($"生命值: {health}, 魔法值: {mana}");
            
            // 如果生命值低，使用药水
            if (health < 50)
            {
                Log("生命值过低，使用药水");
                await UseHealthPotion(token);
                
                // 修改生命值为满
                byte[] fullHealth = BitConverter.GetBytes(100);
                await SwitchConnection.PointerPoke(fullHealth, _playerHealthPointer, token);
            }
            
            await Task.Delay(1000, token);
        }
    }
    
    private async Task UseHealthPotion(CancellationToken token)
    {
        // 打开背包
        await Click(SwitchButton.X, 1000, token);
        
        // 选择药水
        await Click(SwitchButton.A, 1000, token);
        
        // 使用
        await Click(SwitchButton.A, 1000, token);
        
        // 关闭背包
        await Click(SwitchButton.B, 1000, token);
    }
}
```

### 示例 5: 批量内存修改

```csharp
public class MemoryEditorBot : SwitchRoutineExecutor<MyBotConfig>
{
    public override async Task MainLoop(CancellationToken token)
    {
        // 批量读取玩家数据
        var playerDataOffsets = new Dictionary<ulong, int>
        {
            { 0x1000, 4 },   // 生命值
            { 0x1004, 4 },   // 魔法值
            { 0x1008, 4 },   // 经验值
            { 0x100C, 4 },   // 金币
            { 0x1010, 1 },   // 等级
        };
        
        byte[] playerData = await SwitchConnection.ReadBytesMultiAsync(playerDataOffsets, token);
        
        int health = BitConverter.ToInt32(playerData, 0);
        int mana = BitConverter.ToInt32(playerData, 4);
        int exp = BitConverter.ToInt32(playerData, 8);
        int gold = BitConverter.ToInt32(playerData, 12);
        byte level = playerData[16];
        
        Log($"等级: {level}, 生命: {health}, 魔法: {mana}, 经验: {exp}, 金币: {gold}");
        
        // 修改数据
        await SwitchConnection.WriteBytesAsync(BitConverter.GetBytes(9999), 0x1000, token);  // 满生命
        await SwitchConnection.WriteBytesAsync(BitConverter.GetBytes(9999), 0x1004, token);  // 满魔法
        await SwitchConnection.WriteBytesAsync(BitConverter.GetBytes(999999), 0x100C, token); // 最大金币
        
        Log("已修改玩家数据");
        
        await Task.Delay(60000, token);
    }
}
```

---

## 附录

### 常用按钮枚举

```csharp
public enum SwitchButton
{
    Y, B, A, X,
    LSTICK, RSTICK,
    L, R,
    ZL, ZR,
    PLUS, MINUS,
    DLEFT, DUP, DRIGHT, DDOWN,
    HOME, CAPTURE
}
```

### 常用摇杆枚举

```csharp
public enum SwitchStick
{
    LEFT,
    RIGHT
}
```

### 屏幕状态枚举

```csharp
public enum ScreenState
{
    Off,
    On
}
```

### 配置参数枚举

```csharp
public enum SwitchConfigureParameter
{
    mainLoopSleepTime,
    keySleepTime,
    echoCommands,
    printScreenData
}
```

### 错误处理最佳实践

```csharp
public class RobustBot : SwitchRoutineExecutor<MyBotConfig>
{
    private int _connectionRetries = 0;
    private const int MaxRetries = 3;
    
    public override async Task InitialStartup(CancellationToken token)
    {
        while (_connectionRetries < MaxRetries)
        {
            try
            {
                Connection.Connect();
                Log("连接成功");
                break;
            }
            catch (Exception ex)
            {
                _connectionRetries++;
                LogUtil.LogSafe(ex, Label);
                
                if (_connectionRetries >= MaxRetries)
                {
                    Log("达到最大重试次数，放弃连接");
                    throw;
                }
                
                Log($"连接失败，{5}秒后重试... ({_connectionRetries}/{MaxRetries})");
                await Task.Delay(5000, token);
            }
        }
    }
    
    public override async Task MainLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                await PerformAction(token);
            }
            catch (Exception ex)
            {
                LogUtil.LogSafe(ex, Label);
                Log("发生错误，尝试恢复...");
                
                // 尝试重新连接
                try
                {
                    Connection.Reset();
                }
                catch
                {
                    Log("无法恢复连接");
                    break;
                }
            }
            
            await Task.Delay(1000, token);
        }
    }
    
    private async Task PerformAction(CancellationToken token)
    {
        // Bot 逻辑...
    }
}
```

---

**文档版本**: 2.0  
**最后更新**: 2024  
**适用于**: SysBot.Base .NET 9.0

