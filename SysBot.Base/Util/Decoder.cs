using System;

namespace SysBot.Base;

/// <summary>
/// sys-botbase协议消息解码器 / Decodes a sys-botbase protocol message into raw data
/// </summary>
/// <remarks>
/// 用于将十六进制字符串格式的响应数据转换为字节数组
/// Used to convert hex string format response data into byte arrays
/// </remarks>
public static class Decoder
{
    /// <summary>
    /// 将十六进制字节字符串转换为字节数组 / Converts hex byte string to byte array
    /// </summary>
    /// <param name="bytes">十六进制字节字符串 / Hex byte string</param>
    /// <returns>转换后的字节数组 / Converted byte array</returns>
    /// <remarks>
    /// 输入的每2个字符代表1个字节
    /// Every 2 characters in the input represent 1 byte
    /// </remarks>
    public static byte[] ConvertHexByteStringToBytes(byte[] bytes)
    {
        var dest = new byte[bytes.Length / 2];
        for (int i = 0; i < dest.Length; i++)
        {
            int ofs = i * 2;
            var _0 = (char)bytes[ofs + 0];
            var _1 = (char)bytes[ofs + 1];
            dest[i] = DecodeTuple(_0, _1);
        }
        return dest;
    }

    /// <summary>
    /// 将十六进制字节字符串转换为字节数组（Span版本） / Converts hex byte string to byte array (Span version)
    /// </summary>
    /// <param name="raw">原始十六进制字节 / Raw hex bytes</param>
    /// <returns>转换后的字节Span / Converted byte span</returns>
    /// <exception cref="NotImplementedException">此方法尚未实现 / This method is not yet implemented</exception>
    public static ReadOnlySpan<byte> ConvertHexByteStringToBytes(ReadOnlySpan<byte> raw)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// 将十六进制字节字符串加载到目标字节数组 / Loads hex bytes to destination byte array
    /// </summary>
    /// <param name="str">十六进制字符串 / Hex string</param>
    /// <param name="dest">目标字节数组 / Destination byte array</param>
    /// <param name="tupleSize">每个字节的字符数（通常为2） / Number of characters per byte (usually 2)</param>
    /// <remarks>
    /// 输入字符串是可选分隔的2字符十六进制值
    /// 目标数组应始终大于或等于写入的字节数
    /// The input string is 2-char hex values optionally separated.
    /// The destination array should always be larger or equal than the bytes written.
    /// </remarks>
    public static void LoadHexBytesTo(ReadOnlySpan<byte> str, Span<byte> dest, int tupleSize)
    {
        // 遍历字符串而不分配内存 / Iterate through the string without allocating
        for (int i = 0, j = 0; i < str.Length; i += tupleSize)
            dest[j++] = DecodeTuple((char)str[i + 0], (char)str[i + 1]);
    }

    /// <summary>
    /// 解码两个十六进制字符为一个字节 / Decodes two hex characters into one byte
    /// </summary>
    /// <param name="_0">高位字符 / High nibble character</param>
    /// <param name="_1">低位字符 / Low nibble character</param>
    /// <returns>解码后的字节 / Decoded byte</returns>
    /// <exception cref="ArgumentOutOfRangeException">如果字符不是有效的十六进制字符 / If character is not a valid hex character</exception>
    private static byte DecodeTuple(char _0, char _1)
    {
        byte result;
        // 解码高位 / Decode high nibble
        if (IsNum(_0))
            result = (byte)((_0 - '0') << 4);
        else if (IsHexUpper(_0))
            result = (byte)((_0 - 'A' + 10) << 4);
        else if (IsHexLower(_0))
            result = (byte)((_0 - 'a' + 10) << 4);
        else
            throw new ArgumentOutOfRangeException(nameof(_0));

        // 解码低位 / Decode low nibble
        if (IsNum(_1))
            result |= (byte)(_1 - '0');
        else if (IsHexUpper(_1))
            result |= (byte)(_1 - 'A' + 10);
        else if (IsHexLower(_1))
            result |= (byte)(_1 - 'a' + 10);
        else
            throw new ArgumentOutOfRangeException(nameof(_1));
        return result;
    }

    /// <summary>
    /// 检查字符是否为小写十六进制字符(a-f) / Checks if character is a lowercase hex character (a-f)
    /// </summary>
    private static bool IsHexLower(char c) => (uint)(c - 'a') <= 5;

    /// <summary>
    /// 检查字符是否为大写十六进制字符(A-F) / Checks if character is an uppercase hex character (A-F)
    /// </summary>
    private static bool IsHexUpper(char c) => (uint)(c - 'A') <= 5;

    /// <summary>
    /// 检查字符是否为数字(0-9) / Checks if character is a digit (0-9)
    /// </summary>
    private static bool IsNum(char c) => (uint)(c - '0') <= 9;
}
