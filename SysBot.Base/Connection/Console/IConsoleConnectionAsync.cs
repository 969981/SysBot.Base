using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// 以异步方式与 <see cref="IConsoleConnection"/> 交互所需的最基本方法 / Bare minimum methods required to interact with a <see cref="IConsoleConnection"/> in an asynchronous manner
/// </summary>
/// <remarks>
/// 提供异步读写和屏幕截图功能
/// Provides asynchronous read/write and screenshot capabilities
/// </remarks>
public interface IConsoleConnectionAsync : IConsoleConnection
{
    /// <summary>
    /// 异步获取屏幕截图数据 / Asynchronously retrieves screenshot data
    /// </summary>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>屏幕截图的字节数组 / Byte array of the screenshot</returns>
    Task<byte[]> PixelPeek(CancellationToken token);

    /// <summary>
    /// 从指定偏移量异步读取字节 / Asynchronously reads bytes from the specified offset
    /// </summary>
    /// <param name="offset">读取位置的偏移量 / Offset to read from</param>
    /// <param name="length">要读取的字节数 / Number of bytes to read</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>读取的字节数组 / Byte array that was read</returns>
    Task<byte[]> ReadBytesAsync(uint offset, int length, CancellationToken token);

    /// <summary>
    /// 异步发送数据缓冲区 / Asynchronously sends a data buffer
    /// </summary>
    /// <param name="buffer">要发送的字节数组 / Byte array to send</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    /// <returns>发送的字节数 / Number of bytes sent</returns>
    ValueTask<int> SendAsync(byte[] buffer, CancellationToken token);

    /// <summary>
    /// 将数据异步写入指定偏移量 / Asynchronously writes data to the specified offset
    /// </summary>
    /// <param name="data">要写入的数据 / Data to write</param>
    /// <param name="offset">写入位置的偏移量 / Offset to write to</param>
    /// <param name="token">取消令牌 / Cancellation token</param>
    Task WriteBytesAsync(byte[] data, uint offset, CancellationToken token);
}
