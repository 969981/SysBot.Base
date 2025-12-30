namespace SysBot.Base;

/// <summary>
/// Settings for bot state configuration.
/// Bot 状态配置的设置。
/// </summary>
public interface IBotStateSettings
{
    /// <summary>
    /// Indicates whether the screen should be turned off.
    /// 指示屏幕是否应关闭。
    /// </summary>
    bool ScreenOff { get; }
}
