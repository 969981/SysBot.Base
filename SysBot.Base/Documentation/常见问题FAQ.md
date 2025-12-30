# SysBot.Base 常见问题解答 (FAQ)

## 📋 目录
1. [连接问题](#连接问题)
2. [内存读写问题](#内存读写问题)
3. [Bot 执行问题](#bot-执行问题)
4. [性能问题](#性能问题)
5. [日志问题](#日志问题)
6. [开发问题](#开发问题)
7. [系统兼容性](#系统兼容性)

---

## 连接问题

### Q1: WiFi 连接失败，提示"无法连接到远程主机"

**A:** 请检查以下几点：

1. **确认 Switch 的 IP 地址**
```csharp
// 在 Switch 上查看 IP: 设置 → 互联网 → 连接状态
var config = new SwitchConnectionConfig
{
    Protocol = SwitchProtocol.WiFi,
    IP = "192.168.1.100",  // 确保这是正确的 IP
    Port = 6000            // 默认端口
};
```

2. **检查防火墙设置**
   - Windows: 允许端口 6000 的入站/出站连接
   - 临时测试: 关闭防火墙进行测试

3. **确认 sys-botbase 正在运行**
   - Switch 主屏幕应该显示 "sys-botbase" 覆盖层
   - 重启 Switch 并确保 CFW 加载了 sys-botbase

4. **网络连通性测试**
```bash
# Windows
ping 192.168.1.100

# 测试端口
telnet 192.168.1.100 6000
```

### Q2: USB 连接失败，提示"设备未找到"

**A:** USB 连接故障排查：

1. **检查 usb-botbase 是否安装**
   - 确保 Switch 上安装了 usb-botbase 而不是 sys-botbase
   - 检查文件路径: `atmosphere/contents/430000000000000B/exefs.nsp`

2. **安装 LibUSB 驱动**
```powershell
# Windows 用户需要使用 Zadig 安装 WinUSB 驱动
# 1. 下载 Zadig: https://zadig.akeo.ie/
# 2. 连接 Switch
# 3. 在 Zadig 中选择 "Nintendo Switch"
# 4. 安装 WinUSB 驱动
```

3. **检查端口号**
```csharp
// 端口号从 0 开始，如果有多个设备，尝试不同的端口
var config = new SwitchConnectionConfig
{
    Protocol = SwitchProtocol.USB,
    Port = 0  // 尝试 0, 1, 2...
};
```

4. **USB 线缆问题**
   - 使用支持数据传输的 USB-C 线缆（不是充电专用线）
   - 尝试不同的 USB 端口
   - 避免使用 USB 集线器

### Q3: 连接时断时续，经常掉线

**A:** 稳定性改进方案：

```csharp
public class StableBot : SwitchRoutineExecutor<MyBotConfig>
{
    private int _connectionLostCount = 0;
    
    public override async Task MainLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                // 定期检查连接状态
                if (!Connection.Connected)
                {
                    Log("检测到连接丢失，尝试重新连接...");
                    await ReconnectAsync(token);
                }
                
                await PerformAction(token);
            }
            catch (Exception ex)
            {
                LogUtil.LogSafe(ex, Label);
                await HandleConnectionError(token);
            }
        }
    }
    
    private async Task ReconnectAsync(CancellationToken token)
    {
        for (int i = 0; i < 3; i++)
        {
            try
            {
                Connection.Connect();
                _connectionLostCount = 0;
                Log("重新连接成功");
                return;
            }
            catch (Exception ex)
            {
                LogUtil.LogSafe(ex, Label);
                await Task.Delay(5000 * (i + 1), token); // 指数退避
            }
        }
        
        throw new Exception("无法重新建立连接");
    }
    
    private async Task HandleConnectionError(CancellationToken token)
    {
        _connectionLostCount++;
        
        if (_connectionLostCount > 10)
        {
            Log("连接频繁失败，可能存在网络问题");
            // 可以发送通知或停止 Bot
        }
        
        await Task.Delay(2000, token);
    }
}
```

**其他建议**:
- WiFi: 使用 5GHz 频段，减少干扰
- 保持 Switch 和路由器距离较近
- 减少网络上其他设备的带宽占用

### Q4: 如何验证连接是否正常工作？

**A:** 连接测试工具：

```csharp
public static class ConnectionTester
{
    public static async Task<bool> TestConnection(ISwitchConnectionAsync connection)
    {
        Console.WriteLine("开始连接测试...");
        
        try
        {
            // 1. 连接测试
            Console.Write("1. 连接到设备... ");
            connection.Connect();
            Console.WriteLine("✓");
            
            // 2. 版本测试
            Console.Write("2. 获取 Botbase 版本... ");
            var version = await connection.GetBotbaseVersion(CancellationToken.None);
            Console.WriteLine($"✓ (版本: {version})");
            
            // 3. Title ID 测试
            Console.Write("3. 获取 Title ID... ");
            var titleId = await connection.GetTitleID(CancellationToken.None);
            Console.WriteLine($"✓ (Title ID: {titleId})");
            
            // 4. 内存读取测试
            Console.Write("4. 读取内存... ");
            var data = await connection.ReadBytesAsync(0x1000, 100, CancellationToken.None);
            Console.WriteLine($"✓ (读取 {data.Length} 字节)");
            
            // 5. 控制器测试
            Console.Write("5. 发送控制器命令... ");
            var cmd = SwitchCommand.Click(SwitchButton.HOME);
            await connection.SendAsync(cmd, CancellationToken.None);
            Console.WriteLine("✓");
            
            Console.WriteLine("\n所有测试通过！连接正常工作。");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✗ 测试失败: {ex.Message}");
            Console.WriteLine($"详细信息: {ex.StackTrace}");
            return false;
        }
        finally
        {
            connection.Disconnect();
        }
    }
}

// 使用
var config = new SwitchConnectionConfig
{
    Protocol = SwitchProtocol.WiFi,
    IP = "192.168.1.100"
};

var connection = config.CreateAsynchronous();
await ConnectionTester.TestConnection(connection);
```

---

## 内存读写问题

### Q5: 读取的内存数据总是全零或错误

**A:** 可能的原因和解决方案：

1. **地址类型错误**
```csharp
// 错误: 使用了错误的地址类型
byte[] data = await connection.ReadBytesAsync(0x7100000000, 100, token); // 绝对地址但用了堆读取

// 正确: 使用对应的方法
byte[] data = await connection.ReadBytesAbsoluteAsync(0x7100000000, 100, token);
```

2. **游戏未加载**
```csharp
// 确保游戏已经加载
var titleId = await connection.GetTitleID(token);
if (titleId == "0000000000000000")
{
    Log("警告: 没有游戏正在运行");
    return;
}

Log($"当前游戏 Title ID: {titleId}");
```

3. **地址计算错误**
```csharp
// 获取基址
ulong heapBase = await connection.GetHeapBaseAsync(token);
ulong mainBase = await connection.GetMainNsoBaseAsync(token);

Log($"堆基址: 0x{heapBase:X16}");
Log($"主基址: 0x{mainBase:X16}");

// 确保使用正确的偏移
var correctOffset = 0x1234;  // 从内存扫描工具获得的偏移
byte[] data = await connection.ReadBytesAsync((uint)correctOffset, 4, token);
```

4. **大小端问题**
```csharp
// Switch 使用小端序
byte[] data = await connection.ReadBytesAsync(0x1000, 4, token);

// 正确读取 uint
uint value = BitConverter.ToUInt32(data, 0);

// 如果需要大端序
uint bigEndianValue = BinaryPrimitives.ReadUInt32BigEndian(data);
```

### Q6: 写入内存后没有效果

**A:** 写入问题排查：

```csharp
public static class MemoryWriteVerifier
{
    public static async Task<bool> WriteAndVerify(
        ISwitchConnectionAsync connection,
        uint offset,
        byte[] data,
        CancellationToken token)
    {
        // 1. 读取原始值
        var original = await connection.ReadBytesAsync(offset, data.Length, token);
        Log($"原始值: {BitConverter.ToString(original)}");
        
        // 2. 写入新值
        await connection.WriteBytesAsync(data, offset, token);
        Log($"写入值: {BitConverter.ToString(data)}");
        
        // 3. 等待一小段时间
        await Task.Delay(100, token);
        
        // 4. 验证写入
        var verify = await connection.ReadBytesAsync(offset, data.Length, token);
        Log($"验证值: {BitConverter.ToString(verify)}");
        
        // 5. 比较
        bool success = verify.SequenceEqual(data);
        if (success)
            Log("✓ 写入成功");
        else
            Log("✗ 写入失败 - 值未改变");
            
        return success;
    }
}
```

**常见原因**:
- 地址受游戏保护（反作弊）
- 写入的是代码段（只读）
- 地址是动态的，每次启动都变化（需要使用指针）

### Q7: 如何找到正确的内存地址？

**A:** 内存扫描策略：

```csharp
public class MemoryScanner
{
    private readonly ISwitchConnectionAsync _connection;
    
    public async Task<List<uint>> ScanForValue(
        uint startOffset,
        uint endOffset,
        byte[] targetValue,
        CancellationToken token)
    {
        var results = new List<uint>();
        var searchLength = targetValue.Length;
        
        Log($"扫描范围: 0x{startOffset:X8} - 0x{endOffset:X8}");
        Log($"目标值: {BitConverter.ToString(targetValue)}");
        
        for (uint offset = startOffset; offset < endOffset; offset += 0x1000)
        {
            try
            {
                var chunk = await _connection.ReadBytesAsync(offset, 0x1000, token);
                
                for (int i = 0; i <= chunk.Length - searchLength; i++)
                {
                    bool match = true;
                    for (int j = 0; j < searchLength; j++)
                    {
                        if (chunk[i + j] != targetValue[j])
                        {
                            match = false;
                            break;
                        }
                    }
                    
                    if (match)
                    {
                        var foundOffset = offset + (uint)i;
                        results.Add(foundOffset);
                        Log($"找到匹配: 0x{foundOffset:X8}");
                    }
                }
            }
            catch
            {
                // 某些区域可能无法访问
            }
        }
        
        Log($"扫描完成，找到 {results.Count} 个匹配");
        return results;
    }
}

// 使用
var scanner = new MemoryScanner(connection);

// 扫描玩家生命值 (假设是 100 = 0x64)
var results = await scanner.ScanForValue(
    0x0,
    0x10000000,
    BitConverter.GetBytes(100),
    token
);
```

**推荐工具**:
- **EdiZon SE**: Switch 上的内存编辑器
- **Atmosphère Cheat Engine**: 作弊码工具
- **PointerSearcher**: 指针扫描工具

---

## Bot 执行问题

### Q8: Bot 执行太快或太慢

**A:** 速度调整：

```csharp
public class SpeedAdjustableBot : SwitchRoutineExecutor<MyBotConfig>
{
    private int _globalDelay = 1000; // 全局延迟
    
    public void SetSpeed(BotSpeed speed)
    {
        _globalDelay = speed switch
        {
            BotSpeed.VerySlow => 3000,
            BotSpeed.Slow => 2000,
            BotSpeed.Normal => 1000,
            BotSpeed.Fast => 500,
            BotSpeed.VeryFast => 250,
            _ => 1000
        };
        
        Log($"速度已设置为: {speed} (延迟: {_globalDelay}ms)");
    }
    
    private async Task SafeClick(SwitchButton button, CancellationToken token)
    {
        await Click(button, _globalDelay, token);
    }
}

public enum BotSpeed
{
    VerySlow,
    Slow,
    Normal,
    Fast,
    VeryFast
}
```

### Q9: Bot 在某个步骤卡住不动

**A:** 超时和故障保护：

```csharp
public class SafeBot : SwitchRoutineExecutor<MyBotConfig>
{
    public override async Task MainLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                // 使用超时
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
                cts.CancelAfter(TimeSpan.FromMinutes(5)); // 5 分钟超时
                
                await PerformActionWithTimeout(cts.Token);
            }
            catch (OperationCanceledException)
            {
                Log("操作超时，尝试恢复...");
                await RecoverFromStuck(token);
            }
        }
    }
    
    private async Task PerformActionWithTimeout(CancellationToken token)
    {
        // 等待战斗结束
        byte[] inBattle = new byte[] { 0x01 };
        bool ended = await ReadUntilChanged(
            0x8000,
            inBattle,
            60000,  // 最多等待 60 秒
            500,
            false,
            false,
            token
        );
        
        if (!ended)
        {
            Log("战斗未在预期时间内结束");
            throw new TimeoutException("等待战斗结束超时");
        }
    }
    
    private async Task RecoverFromStuck(CancellationToken token)
    {
        Log("执行恢复流程...");
        
        // 尝试按 B 键退出
        for (int i = 0; i < 10; i++)
        {
            await Click(SwitchButton.B, 500, token);
        }
        
        // 按 HOME 键
        await Click(SwitchButton.HOME, 1000, token);
        
        // 重新进入游戏
        await Click(SwitchButton.HOME, 1000, token);
        
        await Task.Delay(5000, token);
    }
}
```

### Q10: 如何处理游戏的随机事件（弹窗、对话等）？

**A:** 事件检测和处理：

```csharp
public class EventHandlerBot : SwitchRoutineExecutor<MyBotConfig>
{
    private readonly uint _dialogIndicatorOffset = 0x5000;
    private readonly uint _popupIndicatorOffset = 0x5100;
    
    public override async Task MainLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            // 检查是否有对话框
            if (await CheckDialog(token))
            {
                await HandleDialog(token);
                continue;
            }
            
            // 检查是否有弹窗
            if (await CheckPopup(token))
            {
                await HandlePopup(token);
                continue;
            }
            
            // 正常逻辑
            await PerformNormalAction(token);
        }
    }
    
    private async Task<bool> CheckDialog(CancellationToken token)
    {
        var data = await SwitchConnection.ReadBytesAsync(_dialogIndicatorOffset, 1, token);
        return data[0] == 0x01; // 0x01 表示有对话
    }
    
    private async Task HandleDialog(CancellationToken token)
    {
        Log("检测到对话，处理中...");
        
        // 快速点击 A 跳过对话
        for (int i = 0; i < 20; i++)
        {
            await Click(SwitchButton.A, 100, token);
            
            // 检查对话是否结束
            if (!await CheckDialog(token))
            {
                Log("对话已结束");
                break;
            }
        }
    }
    
    private async Task<bool> CheckPopup(CancellationToken token)
    {
        var data = await SwitchConnection.ReadBytesAsync(_popupIndicatorOffset, 1, token);
        return data[0] == 0x01;
    }
    
    private async Task HandlePopup(CancellationToken token)
    {
        Log("检测到弹窗，关闭中...");
        await Click(SwitchButton.B, 1000, token);
    }
}
```

---

## 性能问题

### Q11: Bot 运行缓慢，CPU 占用高

**A:** 性能优化：

```csharp
public class OptimizedBot : SwitchRoutineExecutor<MyBotConfig>
{
    // 1. 使用缓存减少重复读取
    private readonly Dictionary<uint, (byte[] Data, DateTime CachedAt)> _cache = new();
    private readonly TimeSpan _cacheLifetime = TimeSpan.FromSeconds(5);
    
    private async Task<byte[]> ReadCached(uint offset, int length, CancellationToken token)
    {
        if (_cache.TryGetValue(offset, out var cached))
        {
            if (DateTime.Now - cached.CachedAt < _cacheLifetime)
                return cached.Data;
        }
        
        var data = await SwitchConnection.ReadBytesAsync(offset, length, token);
        _cache[offset] = (data, DateTime.Now);
        return data;
    }
    
    // 2. 批量操作
    public override async Task MainLoop(CancellationToken token)
    {
        // 一次性读取多个值
        var offsets = new Dictionary<ulong, int>
        {
            { 0x1000, 4 },
            { 0x1010, 4 },
            { 0x1020, 4 }
        };
        
        var data = await SwitchConnection.ReadBytesMultiAsync(offsets, token);
        
        // 解析数据
        var health = BitConverter.ToInt32(data, 0);
        var mana = BitConverter.ToInt32(data, 4);
        var stamina = BitConverter.ToInt32(data, 8);
        
        // 3. 减少不必要的日志
        if (_actionCount % 100 == 0) // 每 100 次记录一次
        {
            Log($"已执行 {_actionCount} 次动作");
        }
    }
    
    // 4. 使用更大的延迟间隔
    private async Task WaitForCondition(
        Func<Task<bool>> condition,
        int maxWaitMs = 30000,
        int checkIntervalMs = 500,  // 增大检查间隔
        CancellationToken token = default)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < maxWaitMs)
        {
            if (await condition())
                return;
                
            await Task.Delay(checkIntervalMs, token);
        }
        
        throw new TimeoutException("等待条件超时");
    }
}
```

### Q12: 多个 Bot 同时运行时性能下降

**A:** 并发控制：

```csharp
public class ConcurrencyLimitedRunner<T> : BotRunner<T> where T : class, IConsoleBotConfig
{
    private readonly SemaphoreSlim _throttle;
    
    public ConcurrencyLimitedRunner(int maxConcurrent = 4)
    {
        _throttle = new SemaphoreSlim(maxConcurrent, maxConcurrent);
    }
    
    public override void StartAll()
    {
        foreach (var bot in Bots)
        {
            _ = StartWithThrottleAsync(bot);
        }
    }
    
    private async Task StartWithThrottleAsync(BotSource<T> botSource)
    {
        await _throttle.WaitAsync();
        try
        {
            botSource.Start();
        }
        finally
        {
            _throttle.Release();
        }
    }
}

// 使用
var runner = new ConcurrencyLimitedRunner<MyBotConfig>(maxConcurrent: 2);
// 同时最多运行 2 个 Bot
```

---

## 日志问题

### Q13: 日志文件太大，占用过多磁盘空间

**A:** 日志管理：

```csharp
public static class LogManager
{
    public static void ConfigureLogging()
    {
        // 设置最大归档文件数
        LogConfig.MaxArchiveFiles = 7; // 只保留 7 天
        
        // 定期清理旧日志
        CleanOldLogs();
    }
    
    private static void CleanOldLogs()
    {
        var logsDir = "logs";
        if (!Directory.Exists(logsDir))
            return;
            
        var cutoffDate = DateTime.Now.AddDays(-7);
        var oldLogs = Directory.GetFiles(logsDir)
            .Where(f => File.GetCreationTime(f) < cutoffDate)
            .ToList();
            
        foreach (var log in oldLogs)
        {
            try
            {
                File.Delete(log);
                Console.WriteLine($"已删除旧日志: {Path.GetFileName(log)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"删除日志失败: {ex.Message}");
            }
        }
    }
}
```

### Q14: 需要将日志发送到 Discord/Telegram

**A:** 自定义日志转发器：

```csharp
public class DiscordLogForwarder : ILogForwarder
{
    private readonly IMessageChannel _channel;
    private readonly Queue<string> _messageQueue = new();
    private readonly Timer _flushTimer;
    
    public DiscordLogForwarder(IMessageChannel channel)
    {
        _channel = channel;
        _flushTimer = new Timer(FlushMessages, null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(5));
    }
    
    public void Forward(string message, string identity)
    {
        lock (_messageQueue)
        {
            _messageQueue.Enqueue($"[{identity}] {message}");
            
            // 如果队列太大，立即刷新
            if (_messageQueue.Count > 10)
            {
                _ = FlushMessagesAsync();
            }
        }
    }
    
    private void FlushMessages(object? state)
    {
        _ = FlushMessagesAsync();
    }
    
    private async Task FlushMessagesAsync()
    {
        List<string> messagesToSend;
        lock (_messageQueue)
        {
            if (_messageQueue.Count == 0)
                return;
                
            messagesToSend = new List<string>(_messageQueue);
            _messageQueue.Clear();
        }
        
        var combined = string.Join("\n", messagesToSend);
        
        // Discord 消息长度限制
        if (combined.Length > 2000)
        {
            combined = combined.Substring(0, 1997) + "...";
        }
        
        await _channel.SendMessageAsync($"```\n{combined}\n```");
    }
}

// 使用
LogUtil.Forwarders.Add(new DiscordLogForwarder(discordChannel));
```

---

## 开发问题

### Q15: 如何调试 Bot 的内存读取问题？

**A:** 内存调试工具：

```csharp
public class MemoryDebugger
{
    public static async Task DumpAndAnalyze(
        ISwitchConnectionAsync connection,
        uint offset,
        int length,
        CancellationToken token)
    {
        Console.WriteLine($"内存转储: 0x{offset:X8}, 长度: {length}");
        Console.WriteLine("─────────────────────────────────────────────────");
        
        var data = await connection.ReadBytesAsync(offset, length, token);
        
        // 十六进制 + ASCII 显示
        for (int i = 0; i < data.Length; i += 16)
        {
            var lineOffset = offset + i;
            var lineLength = Math.Min(16, data.Length - i);
            
            // 偏移量
            Console.Write($"{lineOffset:X8}  ");
            
            // 十六进制
            for (int j = 0; j < 16; j++)
            {
                if (j < lineLength)
                    Console.Write($"{data[i + j]:X2} ");
                else
                    Console.Write("   ");
                    
                if (j == 7)
                    Console.Write(" ");
            }
            
            Console.Write(" |");
            
            // ASCII
            for (int j = 0; j < lineLength; j++)
            {
                byte b = data[i + j];
                char c = (b >= 32 && b < 127) ? (char)b : '.';
                Console.Write(c);
            }
            
            Console.WriteLine("|");
        }
        
        Console.WriteLine("─────────────────────────────────────────────────");
        
        // 数据类型解析
        Console.WriteLine("\n可能的数据类型:");
        if (data.Length >= 4)
        {
            var uint32 = BitConverter.ToUInt32(data, 0);
            var int32 = BitConverter.ToInt32(data, 0);
            var float32 = BitConverter.ToSingle(data, 0);
            
            Console.WriteLine($"UInt32: {uint32} (0x{uint32:X8})");
            Console.WriteLine($"Int32: {int32}");
            Console.WriteLine($"Float: {float32}");
        }
        
        if (data.Length >= 8)
        {
            var uint64 = BitConverter.ToUInt64(data, 0);
            var int64 = BitConverter.ToInt64(data, 0);
            var double64 = BitConverter.ToDouble(data, 0);
            
            Console.WriteLine($"UInt64: {uint64} (0x{uint64:X16})");
            Console.WriteLine($"Int64: {int64}");
            Console.WriteLine($"Double: {double64}");
        }
    }
}

// 使用
await MemoryDebugger.DumpAndAnalyze(connection, 0x1000, 64, token);
```

### Q16: 如何为 Bot 添加配置界面？

**A:** 简单的命令行配置：

```csharp
public class BotConfigurator
{
    public static MyBotConfig ConfigureInteractively()
    {
        var config = new MyBotConfig();
        
        Console.WriteLine("=== Bot 配置向导 ===\n");
        
        // 协议选择
        Console.WriteLine("选择连接协议:");
        Console.WriteLine("1. WiFi");
        Console.WriteLine("2. USB");
        Console.Write("选择 (1-2): ");
        
        var protocolChoice = Console.ReadLine();
        config.Protocol = protocolChoice == "2" ? SwitchProtocol.USB : SwitchProtocol.WiFi;
        
        if (config.Protocol == SwitchProtocol.WiFi)
        {
            // IP 配置
            Console.Write("输入 Switch IP 地址 [192.168.1.100]: ");
            var ip = Console.ReadLine();
            config.IP = string.IsNullOrWhiteSpace(ip) ? "192.168.1.100" : ip;
            
            Console.Write("输入端口 [6000]: ");
            var port = Console.ReadLine();
            config.Port = int.TryParse(port, out var p) ? p : 6000;
        }
        else
        {
            Console.Write("输入 USB 端口号 [0]: ");
            var port = Console.ReadLine();
            config.Port = int.TryParse(port, out var p) ? p : 0;
        }
        
        // 自定义设置
        Console.Write("输入动作延迟 (毫秒) [1000]: ");
        var delay = Console.ReadLine();
        config.ActionDelay = int.TryParse(delay, out var d) ? d : 1000;
        
        Console.Write("启用详细日志? (y/n) [y]: ");
        var logging = Console.ReadLine();
        config.EnableLogging = logging?.ToLower() != "n";
        
        // 显示配置摘要
        Console.WriteLine("\n配置摘要:");
        Console.WriteLine($"协议: {config.Protocol}");
        if (config.Protocol == SwitchProtocol.WiFi)
            Console.WriteLine($"IP: {config.IP}:{config.Port}");
        else
            Console.WriteLine($"USB 端口: {config.Port}");
        Console.WriteLine($"动作延迟: {config.ActionDelay}ms");
        Console.WriteLine($"详细日志: {config.EnableLogging}");
        
        Console.Write("\n确认配置? (y/n): ");
        var confirm = Console.ReadLine();
        
        if (confirm?.ToLower() != "y")
        {
            Console.WriteLine("配置已取消");
            return ConfigureInteractively(); // 重新配置
        }
        
        return config;
    }
}

// 使用
var config = BotConfigurator.ConfigureInteractively();
var bot = new MyCustomBot(config);
```

---

## 系统兼容性

### Q17: Linux/Mac 支持情况？

**A:** 跨平台注意事项：

**.NET 9.0 支持所有主流平台**，但需要注意：

**Linux:**
```bash
# 安装依赖
sudo apt-get install libusb-1.0-0-dev

# 运行 Bot
dotnet run
```

**macOS:**
```bash
# 安装 Homebrew (如果未安装)
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"

# 安装 libusb
brew install libusb

# 运行 Bot
dotnet run
```

**USB 权限 (Linux):**
```bash
# 创建 udev 规则
sudo nano /etc/udev/rules.d/99-switch.rules

# 添加内容:
# SUBSYSTEM=="usb", ATTR{idVendor}=="057e", ATTR{idProduct}=="3000", MODE="0666"

# 重新加载规则
sudo udevadm control --reload-rules
sudo udevadm trigger
```

### Q18: .NET Framework 项目能否使用 SysBot.Base？

**A:** SysBot.Base 仅支持 .NET 9.0+（跨平台）。

如果你的项目使用 .NET Framework，需要升级到 .NET 9.0：

```xml
<!-- 旧项目 -->
<TargetFramework>net48</TargetFramework>

<!-- 升级后 -->
<TargetFramework>net9.0</TargetFramework>
```

**迁移指南**: https://docs.microsoft.com/dotnet/core/porting/

---

## 附加资源

### 有用的链接

- **官方仓库**: https://github.com/Eppin/SysBot.Base
- **sys-botbase**: https://github.com/olliz0r/sys-botbase
- **usb-botbase**: https://github.com/olliz0r/usb-botbase
- **.NET 文档**: https://docs.microsoft.com/dotnet/
- **Switch 破解社区**: https://gbatemp.net/

### 社区支持

如果你的问题没有在这里得到解答：

1. 检查 GitHub Issues
2. 在 Discord 社区提问
3. 阅读源代码注释
4. 查看示例项目

---

**文档版本**: 1.0  
**最后更新**: 2024  
**贡献者**: 欢迎提交问题和答案补充！

