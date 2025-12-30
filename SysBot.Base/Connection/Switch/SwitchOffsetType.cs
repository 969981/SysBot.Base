using System;
using System.Collections.Generic;

namespace SysBot.Base;

/// <summary>
/// Different offset types that can be pointed to for read/write requests.
/// 可用于读取/写入请求的不同偏移类型。
/// </summary>
public enum SwitchOffsetType
{
    /// <summary>
    /// Heap base offset
    /// 堆基址偏移
    /// </summary>
    Heap,

    /// <summary>
    /// Main NSO base offset
    /// 主 NSO 基址偏移
    /// </summary>
    Main,

    /// <summary>
    /// Raw offset (arbitrary)
    /// 原始偏移(任意)
    /// </summary>
    Absolute,
}

/// <summary>
/// Interface for building Switch commands based on offset type.
/// 基于偏移类型构建 Switch 命令的接口。
/// </summary>
public interface ICommandBuilder
{
    /// <summary>
    /// Gets the offset type this command builder uses.
    /// 获取此命令构建器使用的偏移类型。
    /// </summary>
    SwitchOffsetType Type { get; }

    /// <summary>
    /// Creates a peek (read) command.
    /// 创建一个查看(读取)命令。
    /// </summary>
    /// <param name="offset">Memory offset to read from. 要读取的内存偏移量。</param>
    /// <param name="length">Number of bytes to read. 要读取的字节数。</param>
    /// <param name="crlf">Whether to append CRLF to the command. 是否在命令后附加 CRLF。</param>
    /// <returns>The command as a byte array. 字节数组形式的命令。</returns>
    byte[] Peek(ulong offset, int length, bool crlf = true);

    /// <summary>
    /// Creates a multi-peek (read multiple) command.
    /// 创建一个多重查看(读取多个)命令。
    /// </summary>
    /// <param name="offsets">Dictionary mapping offsets to read lengths. 将偏移量映射到读取长度的字典。</param>
    /// <param name="crlf">Whether to append CRLF to the command. 是否在命令后附加 CRLF。</param>
    /// <returns>The command as a byte array. 字节数组形式的命令。</returns>
    byte[] PeekMulti(IReadOnlyDictionary<ulong, int> offsets, bool crlf = true);

    /// <summary>
    /// Creates a poke (write) command.
    /// 创建一个写入命令。
    /// </summary>
    /// <param name="offset">Memory offset to write to. 要写入的内存偏移量。</param>
    /// <param name="data">Data to write. 要写入的数据。</param>
    /// <param name="crlf">Whether to append CRLF to the command. 是否在命令后附加 CRLF。</param>
    /// <returns>The command as a byte array. 字节数组形式的命令。</returns>
    byte[] Poke(ulong offset, ReadOnlySpan<byte> data, bool crlf = true);
}

/// <summary>
/// Utility class providing command builders for different offset types.
/// 为不同偏移类型提供命令构建器的实用程序类。
/// </summary>
public static class SwitchOffsetTypeUtil
{
    /// <summary>Heap offset command builder 堆偏移命令构建器</summary>
    public static readonly HeapCommand Heap = new();
    /// <summary>Main NSO offset command builder 主 NSO 偏移命令构建器</summary>
    public static readonly MainCommand Main = new();
    /// <summary>Absolute offset command builder 绝对偏移命令构建器</summary>
    public static readonly AbsoluteCommand Absolute = new();
}

/// <summary>
/// Heap base offset
/// 堆基址偏移
/// </summary>
public sealed class HeapCommand : ICommandBuilder
{
    /// <inheritdoc/>
    public SwitchOffsetType Type => SwitchOffsetType.Heap;

    /// <inheritdoc/>
    public byte[] Peek(ulong offset, int length, bool crlf = true) => SwitchCommand.Peek((uint)offset, length, crlf);

    /// <inheritdoc/>
    public byte[] PeekMulti(IReadOnlyDictionary<ulong, int> offsets, bool crlf = true) => SwitchCommand.PeekMulti(offsets, crlf);

    /// <inheritdoc/>
    public byte[] Poke(ulong offset, ReadOnlySpan<byte> data, bool crlf = true) => SwitchCommand.Poke((uint)offset, data, crlf);
}

/// <summary>
/// Main NSO base offset
/// 主 NSO 基址偏移
/// </summary>
public sealed class MainCommand : ICommandBuilder
{
    /// <inheritdoc/>
    public SwitchOffsetType Type => SwitchOffsetType.Main;

    /// <inheritdoc/>
    public byte[] Peek(ulong offset, int length, bool crlf = true) => SwitchCommand.PeekMain(offset, length, crlf);

    /// <inheritdoc/>
    public byte[] PeekMulti(IReadOnlyDictionary<ulong, int> offsets, bool crlf = true) => SwitchCommand.PeekMainMulti(offsets, crlf);

    /// <inheritdoc/>
    public byte[] Poke(ulong offset, ReadOnlySpan<byte> data, bool crlf = true) => SwitchCommand.PokeMain(offset, data, crlf);
}

/// <summary>
/// Raw offset (arbitrary)
/// 原始偏移(任意)
/// </summary>
public sealed class AbsoluteCommand : ICommandBuilder
{
    /// <inheritdoc/>
    public SwitchOffsetType Type => SwitchOffsetType.Absolute;

    /// <inheritdoc/>
    public byte[] Peek(ulong offset, int length, bool crlf = true) => SwitchCommand.PeekAbsolute(offset, length, crlf);

    /// <inheritdoc/>
    public byte[] PeekMulti(IReadOnlyDictionary<ulong, int> offsets, bool crlf = true) => SwitchCommand.PeekAbsoluteMulti(offsets, crlf);

    /// <inheritdoc/>
    public byte[] Poke(ulong offset, ReadOnlySpan<byte> data, bool crlf = true) => SwitchCommand.PokeAbsolute(offset, data, crlf);
}
