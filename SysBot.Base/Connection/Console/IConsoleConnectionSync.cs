using System;

namespace SysBot.Base;

/// <summary>
/// 以同步方式与 <see cref="IConsoleConnection"/> 交互所需的最基本方法 / Bare minimum methods required to interact with a <see cref="IConsoleConnection"/> in a synchronous manner
/// </summary>
/// <remarks>
/// 提供同步读写功能，适用于不需要异步操作的场景
/// Provides synchronous read/write capabilities for scenarios that don't require async operations
/// </remarks>
public interface IConsoleConnectionSync : IConsoleConnection
{
    /// <summary>
    /// 从指定偏移量同步读取字节 / Synchronously reads bytes from the specified offset
    /// </summary>
    /// <param name="offset">读取位置的偏移量 / Offset to read from</param>
    /// <param name="length">要读取的字节数 / Number of bytes to read</param>
    /// <returns>读取的字节数组 / Byte array that was read</returns>
    byte[] ReadBytes(uint offset, int length);

    /// <summary>
    /// 同步发送数据缓冲区 / Synchronously sends a data buffer
    /// </summary>
    /// <param name="buffer">要发送的字节数组 / Byte array to send</param>
    /// <returns>发送的字节数 / Number of bytes sent</returns>
    int Send(byte[] buffer);

    /// <summary>
    /// 将数据同步写入指定偏移量 / Synchronously writes data to the specified offset
    /// </summary>
    /// <param name="data">要写入的数据 / Data to write</param>
    /// <param name="offset">写入位置的偏移量 / Offset to write to</param>
    void WriteBytes(ReadOnlySpan<byte> data, uint offset);
}
