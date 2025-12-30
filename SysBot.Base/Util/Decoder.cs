using System;

namespace SysBot.Base;

/// <summary>
/// Decodes a sys-botbase protocol message into raw data.
/// 将 sys-botbase 协议消息解码为原始数据。
/// </summary>
public static class Decoder
{
    /// <summary>
    /// Converts a hex byte string to a byte array.
    /// 将十六进制字节字符串转换为字节数组。
    /// </summary>
    /// <param name="bytes">The hex byte string as a span. 十六进制字节字符串的跨度。</param>
    /// <returns>The decoded byte array. 解码后的字节数组。</returns>
    public static byte[] ConvertHexByteStringToBytes(ReadOnlySpan<byte> bytes)
    {
        var dest = new byte[bytes.Length / 2];
        LoadHexBytesTo(bytes, dest, 2);
        return dest;
    }

    /// <summary>
    /// Loads hex bytes from a string span into a destination byte span.
    /// 从字符串跨度加载十六进制字节到目标字节跨度。
    /// </summary>
    /// <param name="str">The source hex string. 源十六进制字符串。</param>
    /// <param name="dest">The destination byte array. 目标字节数组。</param>
    /// <param name="tupleSize">The size of each hex tuple (typically 2 for byte pairs). 每个十六进制元组的大小(字节对通常为 2)。</param>
    public static void LoadHexBytesTo(ReadOnlySpan<byte> str, Span<byte> dest, int tupleSize)
    {
        // The input string is 2-char hex values optionally separated.
        // The destination array should always be larger or equal than the bytes written. Let the runtime bounds check us.
        // Iterate through the string without allocating.
        for (int i = 0, j = 0; i < str.Length; i += tupleSize)
            dest[j++] = DecodeTuple((char)str[i + 0], (char)str[i + 1]);
    }

    /// <summary>
    /// Decodes a two-character hex tuple into a single byte.
    /// 将两个字符的十六进制元组解码为单个字节。
    /// </summary>
    /// <param name="_0">The first hex character. 第一个十六进制字符。</param>
    /// <param name="_1">The second hex character. 第二个十六进制字符。</param>
    /// <returns>The decoded byte value. 解码后的字节值。</returns>
    private static byte DecodeTuple(char _0, char _1)
    {
        return (byte)(DecodeChar(_0) << 4 | DecodeChar(_1));

        static int DecodeChar(char x)
        {
            if (char.IsAsciiDigit(x))
                return (byte)(x - '0');
            if (char.IsAsciiHexDigitUpper(x))
                return (byte)(x - 'A' + 10);
            if (char.IsAsciiHexDigitLower(x))
                return (byte)(x - 'a' + 10);
            throw new ArgumentOutOfRangeException(nameof(_0));
        }
    }
}
