using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SysBot.Base;

/// <summary>
/// Encodes commands to be sent as a <see cref="byte"/> array to a Nintendo Switch running a sys-module.
/// 将命令编码为 <see cref="byte"/> 数组,以发送到运行 sys-module 的 Nintendo Switch。
/// </summary>
public static class SwitchCommand
{
    private static readonly Encoding Encoder = Encoding.ASCII;

    /// <summary>
    /// Encodes a command string to bytes.
    /// 将命令字符串编码为字节。
    /// </summary>
    private static byte[] Encode(string command, bool crlf = true)
    {
        if (crlf)
            command += "\r\n";
        return Encoder.GetBytes(command);
    }

    /// <summary>
    /// Converts byte array to hex string.
    /// 将字节数组转换为十六进制字符串。
    /// </summary>
    private static string ToHex(byte[] data)
        => string.Concat(data.Select(z => $"{z:X2}"));

    /// <summary>
    /// Encodes pointer jumps to string.
    /// 将指针跳转编码为字符串。
    /// </summary>
    private static string Encode(IEnumerable<long> jumps)
        => string.Concat(jumps.Select(z => $" {z}"));

    /// <summary>
    /// Encodes offset-size dictionary to string.
    /// 将偏移量-大小字典编码为字符串。
    /// </summary>
    private static string Encode(IReadOnlyDictionary<ulong, int> offsetSizeDictionary)
        => string.Concat(offsetSizeDictionary.Select(z => $" 0x{z.Key:X16} {z.Value}"));

    /// <summary>
    /// Converts byte span to hex string.
    /// 将字节跨度转换为十六进制字符串。
    /// </summary>
    private static string ToHex(ReadOnlySpan<byte> data)
    {
        var result = new StringBuilder(data.Length * 2);
        foreach (var b in data)
            result.Append(b.ToString("X2"));
        return result.ToString();
    }

    /// <summary>
    /// Removes the virtual controller from the bot. Allows physical controllers to control manually.
    /// 从 Bot 中移除虚拟控制器。允许物理控制器手动控制。
    /// </summary>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] DetachController(bool crlf = true)
        => Encode("detachController", crlf);

    /// <summary>
    /// Configures the sys-botbase parameter to the specified value.
    /// 将 sys-botbase 参数配置为指定值。
    /// </summary>
    /// <param name="p">The parameter to configure. 要配置的参数。</param>
    /// <param name="ms">The value in milliseconds. 以毫秒为单位的值。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] Configure(SwitchConfigureParameter p, int ms, bool crlf = true)
        => Encode($"configure {p} {ms}", crlf);

    /*
     *
     * Controller Button Commands
     * 控制器按钮命令
     *
     */

    /// <summary>
    /// Presses and releases a <see cref="SwitchButton"/> for 50ms.
    /// 按下并释放 <see cref="SwitchButton"/> 50 毫秒。
    /// </summary>
    /// <remarks>
    /// Press &amp; Release timing is performed by the console automatically.
    /// 按下和释放的时间由主机自动执行。
    /// </remarks>
    /// <param name="button">Button to click. 要点击的按钮。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] Click(SwitchButton button, bool crlf = true)
        => Encode($"click {button}", crlf);

    /// <summary>
    /// Presses and does NOT release a <see cref="SwitchButton"/>.
    /// 按下但不释放 <see cref="SwitchButton"/>。
    /// </summary>
    /// <param name="button">Button to hold. 要按住的按钮。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] Hold(SwitchButton button, bool crlf = true)
        => Encode($"press {button}", crlf);

    /// <summary>
    /// Releases the held <see cref="SwitchButton"/>.
    /// 释放按住的 <see cref="SwitchButton"/>。
    /// </summary>
    /// <param name="button">Button to release. 要释放的按钮。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] Release(SwitchButton button, bool crlf = true)
        => Encode($"release {button}", crlf);

    /*
     *
     * Controller Stick Commands
     * 控制器摇杆命令
     *
     */

    /// <summary>
    /// Sets the specified <see cref="stick"/> to the desired <see cref="x"/> and <see cref="y"/> positions.
    /// 将指定的 <see cref="stick"/> 设置为所需的 <see cref="x"/> 和 <see cref="y"/> 位置。
    /// </summary>
    /// <param name="stick">Stick to reset. 要重置的摇杆。</param>
    /// <param name="x">X position. X 位置。</param>
    /// <param name="y">Y position. Y 位置。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] SetStick(SwitchStick stick, short x, short y, bool crlf = true)
        => Encode($"setStick {stick} {x} {y}", crlf);

    /// <summary>
    /// Resets the specified <see cref="stick"/> to (0,0)
    /// 将指定的 <see cref="stick"/> 重置为 (0,0)
    /// </summary>
    /// <param name="stick">Stick to reset. 要重置的摇杆。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] ResetStick(SwitchStick stick, bool crlf = true)
        => SetStick(stick, 0, 0, crlf);

    /*
     *
     * Hid Commands
     * HID 命令
     *
     */

    /// <summary>
    /// Types a keyboard key.
    /// 输入键盘按键。
    /// </summary>
    /// <param name="key">Keyboard key to type. 要输入的键盘按键。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] TypeKey(HidKeyboardKey key, bool crlf = true)
        => Encode($"key {(int)key}", crlf);

    /// <summary>
    /// Types multiple keyboard keys.
    /// 输入多个键盘按键。
    /// </summary>
    /// <param name="keys">Keyboard keys to type. 要输入的键盘按键。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] TypeMultipleKeys(IEnumerable<HidKeyboardKey> keys, bool crlf = true)
        => Encode($"key{string.Concat(keys.Select(z => $" {(int)z}"))}", crlf);

    /*
     *
     * Memory I/O Commands
     * 内存 I/O 命令
     *
     */

    /// <summary>
    /// Requests the Bot to send <see cref="count"/> bytes from <see cref="offset"/>.
    /// 请求 Bot 从 <see cref="offset"/> 发送 <see cref="count"/> 字节。
    /// </summary>
    /// <param name="offset">Address of the data. 数据的地址。</param>
    /// <param name="count">Amount of bytes. 字节数量。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] Peek(uint offset, int count, bool crlf = true)
        => Encode($"peek 0x{offset:X8} {count}", crlf);

    /// <summary>
    /// Requests the Bot to send concat bytes from offsets of sizes in the <see cref="offsetSizeDictionary"/> relative to the heap.
    /// 请求 Bot 从相对于堆的 <see cref="offsetSizeDictionary"/> 中的偏移量和大小发送连接字节。
    /// </summary>
    /// <param name="offsetSizeDictionary">Dictionary of offset and sizes to be looked up. 要查找的偏移量和大小的字典。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PeekMulti(IReadOnlyDictionary<ulong, int> offsetSizeDictionary, bool crlf = true)
        => Encode($"peekMulti{Encode(offsetSizeDictionary)}", crlf);

    /// <summary>
    /// Sends the Bot <see cref="data"/> to be written to <see cref="offset"/>.
    /// 向 Bot 发送要写入 <see cref="offset"/> 的 <see cref="data"/>。
    /// </summary>
    /// <param name="offset">Address of the data. 数据的地址。</param>
    /// <param name="data">Data to write. 要写入的数据。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] Poke(uint offset, ReadOnlySpan<byte> data, bool crlf = true)
        => Encode($"poke 0x{offset:X8} 0x{ToHex(data)}", crlf);

    /// <summary>
    /// Requests the Bot to send <see cref="count"/> bytes from absolute <see cref="offset"/>.
    /// 请求 Bot 从绝对 <see cref="offset"/> 发送 <see cref="count"/> 字节。
    /// </summary>
    /// <param name="offset">Absolute address of the data. 数据的绝对地址。</param>
    /// <param name="count">Amount of bytes. 字节数量。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PeekAbsolute(ulong offset, int count, bool crlf = true)
        => Encode($"peekAbsolute 0x{offset:X16} {count}", crlf);

    /// <summary>
    /// Requests the Bot to send concat bytes from offsets of sizes in the <see cref="offsetSizeDictionary"/> in absolute space.
    /// 请求 Bot 从绝对空间中 <see cref="offsetSizeDictionary"/> 的偏移量和大小发送连接字节。
    /// </summary>
    /// <param name="offsetSizeDictionary">Dictionary of offset and sizes to be looked up. 要查找的偏移量和大小的字典。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PeekAbsoluteMulti(IReadOnlyDictionary<ulong, int> offsetSizeDictionary, bool crlf = true)
        => Encode($"peekAbsoluteMulti{Encode(offsetSizeDictionary)}", crlf);

    /// <summary>
    /// Sends the Bot <see cref="data"/> to be written to absolute <see cref="offset"/>.
    /// 向 Bot 发送要写入绝对 <see cref="offset"/> 的 <see cref="data"/>。
    /// </summary>
    /// <param name="offset">Absolute address of the data. 数据的绝对地址。</param>
    /// <param name="data">Data to write. 要写入的数据。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PokeAbsolute(ulong offset, ReadOnlySpan<byte> data, bool crlf = true)
        => Encode($"pokeAbsolute 0x{offset:X16} 0x{ToHex(data)}", crlf);

    /// <summary>
    /// Requests the Bot to send <see cref="count"/> bytes from main <see cref="offset"/>.
    /// 请求 Bot 从主 <see cref="offset"/> 发送 <see cref="count"/> 字节。
    /// </summary>
    /// <param name="offset">Main NSO address of the data. 数据的主 NSO 地址。</param>
    /// <param name="count">Amount of bytes. 字节数量。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PeekMain(ulong offset, int count, bool crlf = true)
        => Encode($"peekMain 0x{offset:X16} {count}", crlf);

    /// <summary>
    /// Requests the Bot to send concat bytes from offsets of sizes in the <see cref="offsetSizeDictionary"/> relative to the main region.
    /// 请求 Bot 从相对于主区域的 <see cref="offsetSizeDictionary"/> 中的偏移量和大小发送连接字节。
    /// </summary>
    /// <param name="offsetSizeDictionary">Dictionary of offset and sizes to be looked up. 要查找的偏移量和大小的字典。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PeekMainMulti(IReadOnlyDictionary<ulong, int> offsetSizeDictionary, bool crlf = true)
        => Encode($"peekMainMulti{Encode(offsetSizeDictionary)}", crlf);

    /// <summary>
    /// Sends the Bot <see cref="data"/> to be written to main <see cref="offset"/>.
    /// 向 Bot 发送要写入主 <see cref="offset"/> 的 <see cref="data"/>。
    /// </summary>
    /// <param name="offset">Main NSO address of the data. 数据的主 NSO 地址。</param>
    /// <param name="data">Data to write. 要写入的数据。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PokeMain(ulong offset, ReadOnlySpan<byte> data, bool crlf = true)
        => Encode($"pokeMain 0x{offset:X16} 0x{ToHex(data)}", crlf);

    /*
     *
     * Pointer Commands
     * 指针命令
     *
     */

    /// <summary>
    /// Requests the Bot to send <see cref="count"/> bytes from pointer traversals defined by <see cref="jumps"/>
    /// 请求 Bot 从由 <see cref="jumps"/> 定义的指针遍历中发送 <see cref="count"/> 字节
    /// </summary>
    /// <param name="jumps">All traversals in the pointer expression. 指针表达式中的所有遍历。</param>
    /// <param name="count">Amount of bytes. 字节数量。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PointerPeek(IEnumerable<long> jumps, int count, bool crlf = true)
        => Encode($"pointerPeek {count}{Encode(jumps)}", crlf);

    /// <summary>
    /// Sends the Bot <see cref="data"/> to be written to the offset at the end pointer traversals defined by <see cref="jumps"/>.
    /// 向 Bot 发送要写入由 <see cref="jumps"/> 定义的指针遍历末端偏移量的 <see cref="data"/>。
    /// </summary>
    /// <param name="jumps">All traversals in the pointer expression. 指针表达式中的所有遍历。</param>
    /// <param name="data">Data to write. 要写入的数据。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PointerPoke(IEnumerable<long> jumps, byte[] data, bool crlf = true)
        => Encode($"pointerPoke 0x{ToHex(data)}{Encode(jumps)}", crlf);

    /// <summary>
    /// Requests the Bot to solve the pointer traversals defined by <see cref="jumps"/> and send the final absolute offset.
    /// 请求 Bot 解析由 <see cref="jumps"/> 定义的指针遍历并发送最终的绝对偏移量。
    /// </summary>
    /// <param name="jumps">All traversals in the pointer expression. 指针表达式中的所有遍历。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PointerAll(IEnumerable<long> jumps, bool crlf = true)
        => Encode($"pointerAll{Encode(jumps)}", crlf);

    /// <summary>
    /// Requests the Bot to solve the pointer traversals defined by <see cref="jumps"/> and send the final offset relative to the heap region.
    /// 请求 Bot 解析由 <see cref="jumps"/> 定义的指针遍历并发送相对于堆区域的最终偏移量。
    /// </summary>
    /// <param name="jumps">All traversals in the pointer expression. 指针表达式中的所有遍历。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] PointerRelative(IEnumerable<long> jumps, bool crlf = true)
        => Encode($"pointerRelative{Encode(jumps)}", crlf);

    /*
     *
     * Process Info Commands
     * 进程信息命令
     *
     */

    /// <summary>
    /// Requests the main NSO base of attached process.
    /// 请求附加进程的主 NSO 基址。
    /// </summary>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] GetMainNsoBase(bool crlf = true)
        => Encode("getMainNsoBase", crlf);

    /// <summary>
    /// Requests the heap base of attached process.
    /// 请求附加进程的堆基址。
    /// </summary>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] GetHeapBase(bool crlf = true)
        => Encode("getHeapBase", crlf);

    /// <summary>
    /// Requests the title id of attached process.
    /// 请求附加进程的 Title ID。
    /// </summary>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] GetTitleID(bool crlf = true)
        => Encode("getTitleID", crlf);

    /// <summary>
    /// Requests the build id of attached process.
    /// 请求附加进程的 Build ID。
    /// </summary>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] GetBuildID(bool crlf = true)
        => Encode("getBuildID", crlf);

    /// <summary>
    /// Requests the sys-botbase or usb-botbase version.
    /// 请求 sys-botbase 或 usb-botbase 版本。
    /// </summary>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] GetBotbaseVersion(bool crlf = true)
        => Encode("getVersion", crlf);

    /// <summary>
    /// Receives requested information about the currently running game application.
    /// 接收有关当前运行的游戏应用程序的请求信息。
    /// </summary>
    /// <param name="info">Valid parameters and their return types: icon (byte[]), version (string), rating (int), author (string), name (string). 有效参数及其返回类型: icon (byte[]), version (string), rating (int), author (string), name (string)。</param>
    /// <param name="crlf">Line terminator (unused by USB's protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] GetGameInfo(ReadOnlySpan<char> info, bool crlf = true)
        => Encode($"game {info}", crlf);

    /// <summary>
    /// Toggles the screen display On/Off, useful for saving power if not needed.
    /// 切换屏幕显示开/关,在不需要时节省电力。
    /// </summary>
    /// <param name="state">Screen state ON. 屏幕状态开启。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] SetScreen(ScreenState state, bool crlf = true)
        => Encode($"screen{(state == ScreenState.On ? "On" : "Off")}", crlf);

    /// <summary>
    /// Checks if a process is running.
    /// 检查进程是否正在运行。
    /// </summary>
    /// <param name="pid">Process ID. 进程 ID。</param>
    /// <param name="crlf">Line terminator (unused by USB protocol). 行终止符(USB 协议不使用)。</param>
    /// <returns>Encoded command bytes. 编码的命令字节。</returns>
    public static byte[] IsProgramRunning(ulong pid, bool crlf = true)
        => Encode($"isProgramRunning 0x{pid:x16}", crlf);
}
