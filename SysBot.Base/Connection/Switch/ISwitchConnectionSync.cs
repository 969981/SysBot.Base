using System;

namespace SysBot.Base;

/// <summary>
/// Exposes the available interactions for synchronous communications with a Nintendo Switch.
/// 公开与 Nintendo Switch 进行同步通信的可用交互。
/// </summary>
public interface ISwitchConnectionSync : IConsoleConnectionSync
{
    /// <summary>
    /// Gets the base address of the main NSO (Nintendo Shared Object) module.
    /// 获取主 NSO (Nintendo Shared Object) 模块的基地址。
    /// </summary>
    /// <returns>The base address of the main NSO module. 主 NSO 模块的基地址。</returns>
    ulong GetMainNsoBase();

    /// <summary>
    /// Gets the base address of the heap memory region.
    /// 获取堆内存区域的基地址。
    /// </summary>
    /// <returns>The base address of the heap. 堆的基地址。</returns>
    ulong GetHeapBase();

    /// <summary>
    /// Reads bytes from main memory at the specified offset.
    /// 从主内存的指定偏移量读取字节。
    /// </summary>
    /// <param name="offset">The offset from the main NSO base address. 相对于主 NSO 基地址的偏移量。</param>
    /// <param name="length">The number of bytes to read. 要读取的字节数。</param>
    /// <returns>A byte array containing the read data. 包含读取数据的字节数组。</returns>
    byte[] ReadBytesMain(ulong offset, int length);

    /// <summary>
    /// Reads bytes from an absolute memory address.
    /// 从绝对内存地址读取字节。
    /// </summary>
    /// <param name="offset">The absolute memory address. 绝对内存地址。</param>
    /// <param name="length">The number of bytes to read. 要读取的字节数。</param>
    /// <returns>A byte array containing the read data. 包含读取数据的字节数组。</returns>
    byte[] ReadBytesAbsolute(ulong offset, int length);

    /// <summary>
    /// Writes bytes to main memory at the specified offset.
    /// 向主内存的指定偏移量写入字节。
    /// </summary>
    /// <param name="data">The byte span to write. 要写入的字节跨度。</param>
    /// <param name="offset">The offset from the main NSO base address. 相对于主 NSO 基地址的偏移量。</param>
    void WriteBytesMain(ReadOnlySpan<byte> data, ulong offset);

    /// <summary>
    /// Writes bytes to an absolute memory address.
    /// 向绝对内存地址写入字节。
    /// </summary>
    /// <param name="data">The byte span to write. 要写入的字节跨度。</param>
    /// <param name="offset">The absolute memory address. 绝对内存地址。</param>
    void WriteBytesAbsolute(ReadOnlySpan<byte> data, ulong offset);
}
