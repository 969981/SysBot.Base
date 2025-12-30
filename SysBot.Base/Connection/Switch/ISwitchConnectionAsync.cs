using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// Exposes the available interactions for asynchronous communications with a Nintendo Switch.
/// 公开与 Nintendo Switch 进行异步通信的可用交互。
/// </summary>
public interface ISwitchConnectionAsync : IConsoleConnectionAsync
{
    /// <summary>
    /// Gets the base address of the main NSO (Nintendo Shared Object) module.
    /// 获取主 NSO (Nintendo Shared Object) 模块的基地址。
    /// </summary>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>The base address of the main NSO module. 主 NSO 模块的基地址。</returns>
    Task<ulong> GetMainNsoBaseAsync(CancellationToken token);

    /// <summary>
    /// Gets the base address of the heap memory region.
    /// 获取堆内存区域的基地址。
    /// </summary>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>The base address of the heap. 堆的基地址。</returns>
    Task<ulong> GetHeapBaseAsync(CancellationToken token);

    /// <summary>
    /// Gets the Title ID of the currently running application.
    /// 获取当前运行的应用程序的 Title ID。
    /// </summary>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>The Title ID as a string. 字符串形式的 Title ID。</returns>
    Task<string> GetTitleID(CancellationToken token);

    /// <summary>
    /// Gets the version of the botbase firmware.
    /// 获取 botbase 固件的版本。
    /// </summary>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>The botbase version as a string. 字符串形式的 botbase 版本。</returns>
    Task<string> GetBotbaseVersion(CancellationToken token);

    /// <summary>
    /// Gets specific game information based on the provided info parameter.
    /// 根据提供的 info 参数获取特定的游戏信息。
    /// </summary>
    /// <param name="info">The type of information to retrieve. 要检索的信息类型。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>The requested game information as a string. 字符串形式的请求游戏信息。</returns>
    Task<string> GetGameInfo(string info, CancellationToken token);

    /// <summary>
    /// Checks whether a program with the specified process ID is currently running.
    /// 检查具有指定进程 ID 的程序是否正在运行。
    /// </summary>
    /// <param name="pid">The process ID to check. 要检查的进程 ID。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>True if the program is running; otherwise, false. 如果程序正在运行则为 true,否则为 false。</returns>
    Task<bool> IsProgramRunning(ulong pid, CancellationToken token);

    /// <summary>
    /// Reads bytes from main memory at the specified offset.
    /// 从主内存的指定偏移量读取字节。
    /// </summary>
    /// <param name="offset">The offset from the main NSO base address. 相对于主 NSO 基地址的偏移量。</param>
    /// <param name="length">The number of bytes to read. 要读取的字节数。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>A byte array containing the read data. 包含读取数据的字节数组。</returns>
    Task<byte[]> ReadBytesMainAsync(ulong offset, int length, CancellationToken token);

    /// <summary>
    /// Reads bytes from an absolute memory address.
    /// 从绝对内存地址读取字节。
    /// </summary>
    /// <param name="offset">The absolute memory address. 绝对内存地址。</param>
    /// <param name="length">The number of bytes to read. 要读取的字节数。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>A byte array containing the read data. 包含读取数据的字节数组。</returns>
    Task<byte[]> ReadBytesAbsoluteAsync(ulong offset, int length, CancellationToken token);

    /// <summary>
    /// Reads multiple byte ranges from memory in a single operation.
    /// 在单个操作中从内存读取多个字节范围。
    /// </summary>
    /// <param name="offsetSize">Dictionary mapping offsets to read lengths. 将偏移量映射到读取长度的字典。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>A byte array containing all read data concatenated. 包含所有串联读取数据的字节数组。</returns>
    Task<byte[]> ReadBytesMultiAsync(IReadOnlyDictionary<ulong, int> offsetSize, CancellationToken token);

    /// <summary>
    /// Reads multiple byte ranges from absolute memory addresses in a single operation.
    /// 在单个操作中从绝对内存地址读取多个字节范围。
    /// </summary>
    /// <param name="offsetSize">Dictionary mapping absolute addresses to read lengths. 将绝对地址映射到读取长度的字典。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>A byte array containing all read data concatenated. 包含所有串联读取数据的字节数组。</returns>
    Task<byte[]> ReadBytesAbsoluteMultiAsync(IReadOnlyDictionary<ulong, int> offsetSize, CancellationToken token);

    /// <summary>
    /// Reads multiple byte ranges from main memory in a single operation.
    /// 在单个操作中从主内存读取多个字节范围。
    /// </summary>
    /// <param name="offsetSize">Dictionary mapping main memory offsets to read lengths. 将主内存偏移量映射到读取长度的字典。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>A byte array containing all read data concatenated. 包含所有串联读取数据的字节数组。</returns>
    Task<byte[]> ReadBytesMainMultiAsync(IReadOnlyDictionary<ulong, int> offsetSize, CancellationToken token);

    /// <summary>
    /// Writes bytes to main memory at the specified offset.
    /// 向主内存的指定偏移量写入字节。
    /// </summary>
    /// <param name="data">The byte array to write. 要写入的字节数组。</param>
    /// <param name="offset">The offset from the main NSO base address. 相对于主 NSO 基地址的偏移量。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    Task WriteBytesMainAsync(byte[] data, ulong offset, CancellationToken token);

    /// <summary>
    /// Writes bytes to an absolute memory address.
    /// 向绝对内存地址写入字节。
    /// </summary>
    /// <param name="data">The byte array to write. 要写入的字节数组。</param>
    /// <param name="offset">The absolute memory address. 绝对内存地址。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    Task WriteBytesAbsoluteAsync(byte[] data, ulong offset, CancellationToken token);

    /// <summary>
    /// Sends a raw command and reads the response.
    /// 发送原始命令并读取响应。
    /// </summary>
    /// <param name="command">The raw command bytes to send. 要发送的原始命令字节。</param>
    /// <param name="length">The expected length of the response. 响应的预期长度。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>A byte array containing the response data. 包含响应数据的字节数组。</returns>
    Task<byte[]> ReadRaw(byte[] command, int length, CancellationToken token);

    /// <summary>
    /// Sends a raw command without expecting a response.
    /// 发送原始命令而不期望响应。
    /// </summary>
    /// <param name="command">The raw command bytes to send. 要发送的原始命令字节。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    Task SendRaw(byte[] command, CancellationToken token);

    /// <summary>
    /// Reads memory by following a pointer chain and returns the data at the final address.
    /// 通过跟随指针链读取内存,并返回最终地址处的数据。
    /// </summary>
    /// <param name="size">The number of bytes to read at the final address. 在最终地址处要读取的字节数。</param>
    /// <param name="jumps">The sequence of pointer offsets to follow. 要跟随的指针偏移量序列。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>A byte array containing the data at the final pointer address. 包含最终指针地址处数据的字节数组。</returns>
    Task<byte[]> PointerPeek(int size, IEnumerable<long> jumps, CancellationToken token);

    /// <summary>
    /// Writes data by following a pointer chain to the final address.
    /// 通过跟随指针链向最终地址写入数据。
    /// </summary>
    /// <param name="data">The byte array to write at the final address. 要在最终地址处写入的字节数组。</param>
    /// <param name="jumps">The sequence of pointer offsets to follow. 要跟随的指针偏移量序列。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    Task PointerPoke(byte[] data, IEnumerable<long> jumps, CancellationToken token);

    /// <summary>
    /// Resolves a pointer chain starting from an absolute base address.
    /// 从绝对基地址开始解析指针链。
    /// </summary>
    /// <param name="jumps">The sequence of pointer offsets to follow. 要跟随的指针偏移量序列。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>The final resolved absolute address. 最终解析的绝对地址。</returns>
    Task<ulong> PointerAll(IEnumerable<long> jumps, CancellationToken token);

    /// <summary>
    /// Resolves a pointer chain starting from the main NSO base address.
    /// 从主 NSO 基地址开始解析指针链。
    /// </summary>
    /// <param name="jumps">The sequence of pointer offsets to follow. 要跟随的指针偏移量序列。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>The final resolved address relative to the main NSO base. 相对于主 NSO 基地址的最终解析地址。</returns>
    Task<ulong> PointerRelative(IEnumerable<long> jumps, CancellationToken token);
}
