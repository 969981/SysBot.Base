namespace SysBot.Base;

/// <summary>
/// Bot状态设置接口 / Bot state settings interface
/// </summary>
/// <remarks>
/// 定义Bot启动时的初始设置选项
/// Defines initial setting options when the bot starts
/// </remarks>
public interface IBotStateSettings
{
    /// <summary>
    /// 是否关闭屏幕以节省电量 / Whether to turn off screen to save power
    /// </summary>
    /// <remarks>
    /// 启用后，Bot启动时会关闭Switch屏幕
    /// When enabled, the Switch screen will be turned off when the bot starts
    /// </remarks>
    bool ScreenOff { get; }
}
