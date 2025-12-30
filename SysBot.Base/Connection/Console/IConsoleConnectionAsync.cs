using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// Bare minimum methods required to interact with a <see cref="IConsoleConnection"/> in an asynchronous manner.
/// 与 <see cref="IConsoleConnection"/> 进行异步交互所需的最基本方法。
/// </summary>
public interface IConsoleConnectionAsync : IConsoleConnection
{
    /// <summary>
    /// Asynchronously sends a buffer of data to the console.
    /// 异步向主机发送数据缓冲区。
    /// </summary>
    /// <param name="buffer">The byte buffer to send. 要发送的字节缓冲区。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>The number of bytes sent. 已发送的字节数。</returns>
    ValueTask<int> SendAsync(byte[] buffer, CancellationToken token);

    /// <summary>
    /// Asynchronously reads bytes from the console memory at the specified offset.
    /// 异步从主机内存的指定偏移量读取字节。
    /// </summary>
    /// <param name="offset">The memory offset to read from. 要读取的内存偏移量。</param>
    /// <param name="length">The number of bytes to read. 要读取的字节数。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    /// <returns>A byte array containing the read data. 包含读取数据的字节数组。</returns>
    Task<byte[]> ReadBytesAsync(uint offset, int length, CancellationToken token);

    /// <summary>
    /// Asynchronously writes bytes to the console memory at the specified offset.
    /// 异步向主机内存的指定偏移量写入字节。
    /// </summary>
    /// <param name="data">The byte array to write. 要写入的字节数组。</param>
    /// <param name="offset">The memory offset to write to. 要写入的内存偏移量。</param>
    /// <param name="token">Cancellation token to cancel the operation. 用于取消操作的取消令牌。</param>
    Task WriteBytesAsync(byte[] data, uint offset, CancellationToken token);
}
