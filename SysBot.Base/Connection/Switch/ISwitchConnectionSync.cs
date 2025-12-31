using System;

namespace SysBot.Base;

/// <summary>
/// 公开与Nintendo Switch进行同步通信的可用交互方法 / Exposes the available interactions for synchronous communications with a Nintendo Switch
/// </summary>
/// <remarks>
/// 提供基本的Switch同步通信功能，包括内存读写和基址获取
/// Provides basic Switch synchronous communication capabilities including memory read/write and base address retrieval
/// </remarks>
public interface ISwitchConnectionSync : IConsoleConnectionSync
{
    /// <summary>
    /// 同步获取堆基址 / Synchronously gets the heap base address
    /// </summary>
    /// <returns>堆基址 / Heap base address</returns>
    ulong GetHeapBase();

    /// <summary>
    /// 同步获取主NSO基址 / Synchronously gets the main NSO base address
    /// </summary>
    /// <returns>主NSO基址 / Main NSO base address</returns>
    ulong GetMainNsoBase();

    /// <summary>
    /// 从绝对地址同步读取字节 / Synchronously reads bytes from absolute address
    /// </summary>
    /// <param name="offset">绝对地址偏移量 / Absolute address offset</param>
    /// <param name="length">要读取的字节数 / Number of bytes to read</param>
    /// <returns>读取的字节数组 / Byte array that was read</returns>
    byte[] ReadBytesAbsolute(ulong offset, int length);

    /// <summary>
    /// 从主NSO基址相对位置同步读取字节 / Synchronously reads bytes from main NSO base relative position
    /// </summary>
    /// <param name="offset">相对主NSO的偏移量 / Offset relative to main NSO</param>
    /// <param name="length">要读取的字节数 / Number of bytes to read</param>
    /// <returns>读取的字节数组 / Byte array that was read</returns>
    byte[] ReadBytesMain(ulong offset, int length);

    /// <summary>
    /// 将数据同步写入绝对地址 / Synchronously writes data to absolute address
    /// </summary>
    /// <param name="data">要写入的数据 / Data to write</param>
    /// <param name="offset">绝对地址偏移量 / Absolute address offset</param>
    void WriteBytesAbsolute(ReadOnlySpan<byte> data, ulong offset);

    /// <summary>
    /// 将数据同步写入主NSO基址相对位置 / Synchronously writes data to main NSO base relative position
    /// </summary>
    /// <param name="data">要写入的数据 / Data to write</param>
    /// <param name="offset">相对主NSO的偏移量 / Offset relative to main NSO</param>
    void WriteBytesMain(ReadOnlySpan<byte> data, ulong offset);
}
