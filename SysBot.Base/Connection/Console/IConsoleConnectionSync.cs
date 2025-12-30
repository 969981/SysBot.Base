using System;

 namespace SysBot.Base;

/// <summary>
/// Bare minimum methods required to interact with a <see cref="IConsoleConnection"/> in a synchronous manner.
/// 与 <see cref="IConsoleConnection"/> 进行同步交互所需的最基本方法。
/// </summary>
public interface IConsoleConnectionSync : IConsoleConnection
{
    /// <summary>
    /// Synchronously sends a buffer of data to the console.
    /// 同步向主机发送数据缓冲区。
    /// </summary>
    /// <param name="buffer">The byte buffer to send. 要发送的字节缓冲区。</param>
    /// <returns>The number of bytes sent. 已发送的字节数。</returns>
    int Send(byte[] buffer);

    /// <summary>
    /// Synchronously reads bytes from the console memory at the specified offset.
    /// 同步从主机内存的指定偏移量读取字节。
    /// </summary>
    /// <param name="offset">The memory offset to read from. 要读取的内存偏移量。</param>
    /// <param name="length">The number of bytes to read. 要读取的字节数。</param>
    /// <returns>A byte array containing the read data. 包含读取数据的字节数组。</returns>
    byte[] ReadBytes(uint offset, int length);

    /// <summary>
    /// Synchronously writes bytes to the console memory at the specified offset.
    /// 同步向主机内存的指定偏移量写入字节。
    /// </summary>
    /// <param name="data">The byte span to write. 要写入的字节跨度。</param>
    /// <param name="offset">The memory offset to write to. 要写入的内存偏移量。</param>
    void WriteBytes(ReadOnlySpan<byte> data, uint offset);
}
