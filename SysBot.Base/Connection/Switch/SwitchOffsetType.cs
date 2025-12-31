using System;
using System.Collections.Generic;

namespace SysBot.Base;

/// <summary>
/// 读写请求的不同偏移类型枚举 / Different offset types that can be pointed to for read/write requests
/// </summary>
/// <remarks>
/// 定义了Switch内存访问的三种基本偏移类型
/// Defines three basic offset types for Switch memory access
/// </remarks>
public enum SwitchOffsetType
{
    /// <summary>
    /// 堆基址偏移 / Heap base offset
    /// </summary>
    Heap,

    /// <summary>
    /// 主NSO基址偏移 / Main NSO base offset
    /// </summary>
    Main,

    /// <summary>
    /// 绝对偏移（任意地址） / Raw offset (arbitrary)
    /// </summary>
    Absolute,
}

/// <summary>
/// 命令构建器接口 / Command builder interface
/// </summary>
/// <remarks>
/// 定义了构建内存读写命令的基本方法
/// Defines basic methods for building memory read/write commands
/// </remarks>
public interface ICommandBuilder
{
    /// <summary>
    /// 偏移类型 / Offset type
    /// </summary>
    SwitchOffsetType Type { get; }

    /// <summary>
    /// 构建读取命令 / Builds a read command
    /// </summary>
    /// <param name="offset">偏移地址 / Offset address</param>
    /// <param name="length">读取长度 / Length to read</param>
    /// <param name="crlf">是否添加CRLF行结束符 / Whether to add CRLF line terminator</param>
    /// <returns>命令字节数组 / Command byte array</returns>
    byte[] Peek(ulong offset, int length, bool crlf = true);

    /// <summary>
    /// 构建批量读取命令 / Builds a batch read command
    /// </summary>
    /// <param name="offsets">偏移地址和长度的字典 / Dictionary of offset addresses and lengths</param>
    /// <param name="crlf">是否添加CRLF行结束符 / Whether to add CRLF line terminator</param>
    /// <returns>命令字节数组 / Command byte array</returns>
    byte[] PeekMulti(IReadOnlyDictionary<ulong, int> offsets, bool crlf = true);

    /// <summary>
    /// 构建写入命令 / Builds a write command
    /// </summary>
    /// <param name="offset">偏移地址 / Offset address</param>
    /// <param name="data">要写入的数据 / Data to write</param>
    /// <param name="crlf">是否添加CRLF行结束符 / Whether to add CRLF line terminator</param>
    /// <returns>命令字节数组 / Command byte array</returns>
    byte[] Poke(ulong offset, ReadOnlySpan<byte> data, bool crlf = true);
}

/// <summary>
/// Switch偏移类型工具类 / Switch offset type utility class
/// </summary>
/// <remarks>
/// 提供预定义的命令构建器实例
/// Provides predefined command builder instances
/// </remarks>
public static class SwitchOffsetTypeUtil
{
    /// <summary>
    /// 绝对地址命令构建器 / Absolute address command builder
    /// </summary>
    public static readonly AbsoluteCommand Absolute = new();

    /// <summary>
    /// 堆地址命令构建器 / Heap address command builder
    /// </summary>
    public static readonly HeapCommand Heap = new();

    /// <summary>
    /// 主NSO地址命令构建器 / Main NSO address command builder
    /// </summary>
    public static readonly MainCommand Main = new();
}

/// <summary>
/// 堆基址命令构建器 / Heap base offset command builder
/// </summary>
/// <remarks>
/// 用于构建相对于堆基址的内存访问命令
/// Used to build memory access commands relative to heap base
/// </remarks>
public sealed class HeapCommand : ICommandBuilder
{
    /// <summary>
    /// 偏移类型为堆 / Offset type is Heap
    /// </summary>
    public SwitchOffsetType Type => SwitchOffsetType.Heap;

    /// <summary>
    /// 构建堆相对读取命令 / Builds heap-relative read command
    /// </summary>
    public byte[] Peek(ulong offset, int length, bool crlf = true) => SwitchCommand.Peek((uint)offset, length, crlf);

    /// <summary>
    /// 构建堆相对批量读取命令 / Builds heap-relative batch read command
    /// </summary>
    public byte[] PeekMulti(IReadOnlyDictionary<ulong, int> offsets, bool crlf = true) => SwitchCommand.PeekMulti(offsets, crlf);

    /// <summary>
    /// 构建堆相对写入命令 / Builds heap-relative write command
    /// </summary>
    public byte[] Poke(ulong offset, ReadOnlySpan<byte> data, bool crlf = true) => SwitchCommand.Poke((uint)offset, data, crlf);
}

/// <summary>
/// 主NSO基址命令构建器 / Main NSO base offset command builder
/// </summary>
/// <remarks>
/// 用于构建相对于主NSO基址的内存访问命令
/// Used to build memory access commands relative to main NSO base
/// </remarks>
public sealed class MainCommand : ICommandBuilder
{
    /// <summary>
    /// 偏移类型为主NSO / Offset type is Main NSO
    /// </summary>
    public SwitchOffsetType Type => SwitchOffsetType.Main;

    /// <summary>
    /// 构建主NSO相对读取命令 / Builds main NSO-relative read command
    /// </summary>
    public byte[] Peek(ulong offset, int length, bool crlf = true) => SwitchCommand.PeekMain(offset, length, crlf);

    /// <summary>
    /// 构建主NSO相对批量读取命令 / Builds main NSO-relative batch read command
    /// </summary>
    public byte[] PeekMulti(IReadOnlyDictionary<ulong, int> offsets, bool crlf = true) => SwitchCommand.PeekMainMulti(offsets, crlf);

    /// <summary>
    /// 构建主NSO相对写入命令 / Builds main NSO-relative write command
    /// </summary>
    public byte[] Poke(ulong offset, ReadOnlySpan<byte> data, bool crlf = true) => SwitchCommand.PokeMain(offset, data, crlf);
}

/// <summary>
/// 绝对地址命令构建器 / Absolute address command builder
/// </summary>
/// <remarks>
/// 用于构建使用绝对地址的内存访问命令
/// Used to build memory access commands using absolute addresses
/// </remarks>
public sealed class AbsoluteCommand : ICommandBuilder
{
    /// <summary>
    /// 偏移类型为绝对地址 / Offset type is Absolute
    /// </summary>
    public SwitchOffsetType Type => SwitchOffsetType.Absolute;

    /// <summary>
    /// 构建绝对地址读取命令 / Builds absolute address read command
    /// </summary>
    public byte[] Peek(ulong offset, int length, bool crlf = true) => SwitchCommand.PeekAbsolute(offset, length, crlf);

    /// <summary>
    /// 构建绝对地址批量读取命令 / Builds absolute address batch read command
    /// </summary>
    public byte[] PeekMulti(IReadOnlyDictionary<ulong, int> offsets, bool crlf = true) => SwitchCommand.PeekAbsoluteMulti(offsets, crlf);

    /// <summary>
    /// 构建绝对地址写入命令 / Builds absolute address write command
    /// </summary>
    public byte[] Poke(ulong offset, ReadOnlySpan<byte> data, bool crlf = true) => SwitchCommand.PokeAbsolute(offset, data, crlf);
}
