namespace SysBot.Base;

/// <summary>
/// Switch连接协议类型 / Switch connection protocol types
/// </summary>
/// <remarks>
/// 定义了与Nintendo Switch通信的两种主要协议
/// Defines the two main protocols for communicating with Nintendo Switch
/// </remarks>
public enum SwitchProtocol
{
    /// <summary>
    /// sys-botbase协议（Wi-Fi连接） / sys-botbase protocol (Wi-Fi connection)
    /// </summary>
    WiFi,

    /// <summary>
    /// usb-botbase协议（USB连接） / usb-botbase protocol (USB connection)
    /// </summary>
    USB,
}
