using System;

namespace SysBot.Base;

/// <summary>
/// 数组工具类 / Array utility class
/// </summary>
/// <remarks>
/// 提供安全的数组切片操作
/// Provides safe array slicing operations
/// </remarks>
internal static class ArrayUtil
{
    /// <summary>
    /// 安全地切片数组 / Safely slices an array
    /// </summary>
    /// <param name="src">源数组 / Source array</param>
    /// <param name="offset">起始偏移量 / Start offset</param>
    /// <param name="length">切片长度 / Slice length</param>
    /// <returns>切片后的新数组 / Sliced new array</returns>
    /// <remarks>
    /// 如果请求的长度超过数组剩余长度，将自动调整为实际可用长度
    /// If the requested length exceeds the remaining array length, it will be automatically adjusted to the actual available length
    /// </remarks>
    public static byte[] SliceSafe(this byte[] src, int offset, int length)
    {
        // 计算剩余长度 / Calculate remaining length
        var delta = src.Length - offset;
        if (delta < length)
            length = delta;

        // 创建新数组并复制数据 / Create new array and copy data
        byte[] data = new byte[length];
        Buffer.BlockCopy(src, offset, data, 0, data.Length);
        return data;
    }
}
