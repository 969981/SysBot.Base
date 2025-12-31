using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// 公开与Nintendo Switch进行异步通信的可用交互方法 / Exposes the available interactions for asynchronous communications with a Nintendo Switch
/// </summary>
/// <remarks>
/// 提供完整的Switch异步通信功能，包括内存读写、指针操作、进程信息等
/// Provides complete Switch asynchronous communication capabilities including memory read/write, pointer operations, process info, etc.
/// </remarks>
public interface ISwitchConnectionAsync : IConsoleConnectionAsync
{
    /// <summary>
    /// 获取botbase版本号 / Gets the botbase version
    /// </summary>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>版本号字符串 / Version string</returns>
    Task<string> GetBotbaseVersion(CancellationToken token);

    /// <summary>
    /// 获取游戏信息 / Gets game information
    /// </summary>
    /// <param name="info">信息类型（如icon、version、name等） / Information type (e.g., icon, version, name)</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>游戏信息字符串 / Game information string</returns>
    Task<string> GetGameInfo(string info, CancellationToken token);

    /// <summary>
    /// 异步获取堆基址 / Asynchronously gets the heap base address
    /// </summary>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>堆基址 / Heap base address</returns>
    Task<ulong> GetHeapBaseAsync(CancellationToken token);

    /// <summary>
    /// 异步获取主NSO基址 / Asynchronously gets the main NSO base address
    /// </summary>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>主NSO基址 / Main NSO base address</returns>
    Task<ulong> GetMainNsoBaseAsync(CancellationToken token);

    /// <summary>
    /// 获取当前运行游戏的标题ID / Gets the title ID of the currently running game
    /// </summary>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>标题ID字符串 / Title ID string</returns>
    Task<string> GetTitleID(CancellationToken token);

    /// <summary>
    /// 检查指定进程是否正在运行 / Checks if the specified process is running
    /// </summary>
    /// <param name="pid">进程ID / Process ID</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>进程正在运行返回true / True if the process is running</returns>
    Task<bool> IsProgramRunning(ulong pid, CancellationToken token);

    /// <summary>
    /// 解析指针路径并返回最终的绝对地址 / Resolves pointer path and returns the final absolute address
    /// </summary>
    /// <param name="jumps">指针跳转序列 / Pointer jump sequence</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>最终绝对地址 / Final absolute address</returns>
    Task<ulong> PointerAll(IEnumerable<long> jumps, CancellationToken token);

    /// <summary>
    /// 通过指针路径读取指定大小的数据 / Reads specified size of data through pointer path
    /// </summary>
    /// <param name="size">要读取的字节数 / Number of bytes to read</param>
    /// <param name="jumps">指针跳转序列 / Pointer jump sequence</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>读取的字节数组 / Byte array that was read</returns>
    Task<byte[]> PointerPeek(int size, IEnumerable<long> jumps, CancellationToken token);

    /// <summary>
    /// 通过指针路径写入数据 / Writes data through pointer path
    /// </summary>
    /// <param name="data">要写入的数据 / Data to write</param>
    /// <param name="jumps">指针跳转序列 / Pointer jump sequence</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    Task PointerPoke(byte[] data, IEnumerable<long> jumps, CancellationToken token);

    /// <summary>
    /// 解析指针路径并返回相对于堆的偏移量 / Resolves pointer path and returns offset relative to heap
    /// </summary>
    /// <param name="jumps">指针跳转序列 / Pointer jump sequence</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>相对堆的偏移量 / Offset relative to heap</returns>
    Task<ulong> PointerRelative(IEnumerable<long> jumps, CancellationToken token);

    /// <summary>
    /// 从绝对地址异步读取字节 / Asynchronously reads bytes from absolute address
    /// </summary>
    /// <param name="offset">绝对地址偏移量 / Absolute address offset</param>
    /// <param name="length">要读取的字节数 / Number of bytes to read</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>读取的字节数组 / Byte array that was read</returns>
    Task<byte[]> ReadBytesAbsoluteAsync(ulong offset, int length, CancellationToken token);

    /// <summary>
    /// 从多个绝对地址批量读取字节 / Batch reads bytes from multiple absolute addresses
    /// </summary>
    /// <param name="offsetSize">偏移量和大小的字典 / Dictionary of offsets and sizes</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>读取的所有字节的合并数组 / Concatenated array of all bytes read</returns>
    Task<byte[]> ReadBytesAbsoluteMultiAsync(IReadOnlyDictionary<ulong, int> offsetSize, CancellationToken token);

    /// <summary>
    /// 从主NSO基址相对位置异步读取字节 / Asynchronously reads bytes from main NSO base relative position
    /// </summary>
    /// <param name="offset">相对主NSO的偏移量 / Offset relative to main NSO</param>
    /// <param name="length">要读取的字节数 / Number of bytes to read</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>读取的字节数组 / Byte array that was read</returns>
    Task<byte[]> ReadBytesMainAsync(ulong offset, int length, CancellationToken token);

    /// <summary>
    /// 从多个主NSO相对地址批量读取字节 / Batch reads bytes from multiple main NSO relative addresses
    /// </summary>
    /// <param name="offsetSize">偏移量和大小的字典 / Dictionary of offsets and sizes</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>读取的所有字节的合并数组 / Concatenated array of all bytes read</returns>
    Task<byte[]> ReadBytesMainMultiAsync(IReadOnlyDictionary<ulong, int> offsetSize, CancellationToken token);

    /// <summary>
    /// 从多个堆相对地址批量读取字节 / Batch reads bytes from multiple heap relative addresses
    /// </summary>
    /// <param name="offsetSize">偏移量和大小的字典 / Dictionary of offsets and sizes</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>读取的所有字节的合并数组 / Concatenated array of all bytes read</returns>
    Task<byte[]> ReadBytesMultiAsync(IReadOnlyDictionary<ulong, int> offsetSize, CancellationToken token);

    /// <summary>
    /// 发送原始命令并读取响应 / Sends raw command and reads response
    /// </summary>
    /// <param name="command">原始命令字节 / Raw command bytes</param>
    /// <param name="length">预期响应长度 / Expected response length</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>响应字节数组 / Response byte array</returns>
    Task<byte[]> ReadRaw(byte[] command, int length, CancellationToken token);

    /// <summary>
    /// 发送原始命令（不等待响应） / Sends raw command (without waiting for response)
    /// </summary>
    /// <param name="command">原始命令字节 / Raw command bytes</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    Task SendRaw(byte[] command, CancellationToken token);

    /// <summary>
    /// 将数据异步写入绝对地址 / Asynchronously writes data to absolute address
    /// </summary>
    /// <param name="data">要写入的数据 / Data to write</param>
    /// <param name="offset">绝对地址偏移量 / Absolute address offset</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    Task WriteBytesAbsoluteAsync(byte[] data, ulong offset, CancellationToken token);

    /// <summary>
    /// 将数据异步写入主NSO基址相对位置 / Asynchronously writes data to main NSO base relative position
    /// </summary>
    /// <param name="data">要写入的数据 / Data to write</param>
    /// <param name="offset">相对主NSO的偏移量 / Offset relative to main NSO</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    Task WriteBytesMainAsync(byte[] data, ulong offset, CancellationToken token);
}
