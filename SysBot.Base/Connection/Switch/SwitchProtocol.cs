namespace SysBot.Base;

/// <summary>
/// Communication protocol types for connecting to a Nintendo Switch.
/// 连接到 Nintendo Switch 的通信协议类型。
/// </summary>
public enum SwitchProtocol
{
    /// <summary>
    /// sys-botbase (WiFi connection)
    /// sys-botbase (WiFi 连接)
    /// </summary>
    WiFi,

    /// <summary>
    /// usb-botbase (USB connection)
    /// usb-botbase (USB 连接)
    /// </summary>
    USB,
}
