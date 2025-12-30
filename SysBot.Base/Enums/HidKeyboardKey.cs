namespace SysBot.Base;

/// <summary>
/// Keyboard keys
/// 键盘按键
/// </summary>
public enum HidKeyboardKey
{
    /// <summary>A key A 键</summary>
    A = 4,
    /// <summary>B key B 键</summary>
    B = 5,
    /// <summary>C key C 键</summary>
    C = 6,
    /// <summary>D key D 键</summary>
    D = 7,
    /// <summary>E key E 键</summary>
    E = 8,
    /// <summary>F key F 键</summary>
    F = 9,
    /// <summary>G key G 键</summary>
    G = 10,
    /// <summary>H key H 键</summary>
    H = 11,
    /// <summary>I key I 键</summary>
    I = 12,
    /// <summary>J key J 键</summary>
    J = 13,
    /// <summary>K key K 键</summary>
    K = 14,
    /// <summary>L key L 键</summary>
    L = 15,
    /// <summary>M key M 键</summary>
    M = 16,
    /// <summary>N key N 键</summary>
    N = 17,
    /// <summary>O key O 键</summary>
    O = 18,
    /// <summary>P key P 键</summary>
    P = 19,
    /// <summary>Q key Q 键</summary>
    Q = 20,
    /// <summary>R key R 键</summary>
    R = 21,
    /// <summary>S key S 键</summary>
    S = 22,
    /// <summary>T key T 键</summary>
    T = 23,
    /// <summary>U key U 键</summary>
    U = 24,
    /// <summary>V key V 键</summary>
    V = 25,
    /// <summary>W key W 键</summary>
    W = 26,
    /// <summary>X key X 键</summary>
    X = 27,
    /// <summary>Y key Y 键</summary>
    Y = 28,
    /// <summary>Z key Z 键</summary>
    Z = 29,
    /// <summary>Number 1 key 数字 1 键</summary>
    D1 = 30,
    /// <summary>Number 2 key 数字 2 键</summary>
    D2 = 31,
    /// <summary>Number 3 key 数字 3 键</summary>
    D3 = 32,
    /// <summary>Number 4 key 数字 4 键</summary>
    D4 = 33,
    /// <summary>Number 5 key 数字 5 键</summary>
    D5 = 34,
    /// <summary>Number 6 key 数字 6 键</summary>
    D6 = 35,
    /// <summary>Number 7 key 数字 7 键</summary>
    D7 = 36,
    /// <summary>Number 8 key 数字 8 键</summary>
    D8 = 37,
    /// <summary>Number 9 key 数字 9 键</summary>
    D9 = 38,
    /// <summary>Number 0 key 数字 0 键</summary>
    D0 = 39,
    /// <summary>Return/Enter key 回车键</summary>
    Return = 40,
    /// <summary>Escape key 退出键</summary>
    Escape = 41,
    /// <summary>Backspace key 退格键</summary>
    Backspace = 42,
    /// <summary>Tab key Tab 键</summary>
    Tab = 43,
    /// <summary>Space bar 空格键</summary>
    Space = 44,
    /// <summary>Minus key 减号键</summary>
    Minus = 45,
    /// <summary>Plus/Equals key 加号/等号键</summary>
    Plus = 46,
    /// <summary>Open bracket key 左方括号键</summary>
    OpenBracket = 47,
    /// <summary>Close bracket key 右方括号键</summary>
    CloseBracket = 48,
    /// <summary>Pipe/Backslash key 竖线/反斜杠键</summary>
    Pipe = 49,
    /// <summary>Tilde key 波浪号键</summary>
    Tilde = 50,
    /// <summary>Semicolon key 分号键</summary>
    Semicolon = 51,
    /// <summary>Quote/Apostrophe key 引号键</summary>
    Quote = 52,
    /// <summary>Backquote/Grave accent key 反引号键</summary>
    Backquote = 53,
    /// <summary>Comma key 逗号键</summary>
    Comma = 54,
    /// <summary>Period key 句号键</summary>
    Period = 55,
    /// <summary>Forward slash key 斜杠键</summary>
    Slash = 56,
    /// <summary>Caps Lock key 大写锁定键</summary>
    CapsLock = 57,
    /// <summary>F1 function key F1 功能键</summary>
    F1 = 58,
    /// <summary>F2 function key F2 功能键</summary>
    F2 = 59,
    /// <summary>F3 function key F3 功能键</summary>
    F3 = 60,
    /// <summary>F4 function key F4 功能键</summary>
    F4 = 61,
    /// <summary>F5 function key F5 功能键</summary>
    F5 = 62,
    /// <summary>F6 function key F6 功能键</summary>
    F6 = 63,
    /// <summary>F7 function key F7 功能键</summary>
    F7 = 64,
    /// <summary>F8 function key F8 功能键</summary>
    F8 = 65,
    /// <summary>F9 function key F9 功能键</summary>
    F9 = 66,
    /// <summary>F10 function key F10 功能键</summary>
    F10 = 67,
    /// <summary>F11 function key F11 功能键</summary>
    F11 = 68,
    /// <summary>F12 function key F12 功能键</summary>
    F12 = 69,
    /// <summary>Print Screen key 打印屏幕键</summary>
    PrintScreen = 70,
    /// <summary>Scroll Lock key 滚动锁定键</summary>
    ScrollLock = 71,
    /// <summary>Pause key 暂停键</summary>
    Pause = 72,
    /// <summary>Insert key 插入键</summary>
    Insert = 73,
    /// <summary>Home key Home 键</summary>
    Home = 74,
    /// <summary>Page Up key 向上翻页键</summary>
    PageUp = 75,
    /// <summary>Delete key 删除键</summary>
    Delete = 76,
    /// <summary>End key End 键</summary>
    End = 77,
    /// <summary>Page Down key 向下翻页键</summary>
    PageDown = 78,
    /// <summary>Right arrow key 右箭头键</summary>
    RightArrow = 79,
    /// <summary>Left arrow key 左箭头键</summary>
    LeftArrow = 80,
    /// <summary>Down arrow key 下箭头键</summary>
    DownArrow = 81,
    /// <summary>Up arrow key 上箭头键</summary>
    UpArrow = 82,
    /// <summary>Num Lock key 数字锁定键</summary>
    NumLock = 83,
    /// <summary>Numpad divide key 小键盘除号键</summary>
    NumPadDivide = 84,
    /// <summary>Numpad multiply key 小键盘乘号键</summary>
    NumPadMultiply = 85,
    /// <summary>Numpad subtract key 小键盘减号键</summary>
    NumPadSubtract = 86,
    /// <summary>Numpad add key 小键盘加号键</summary>
    NumPadAdd = 87,
    /// <summary>Numpad enter key 小键盘回车键</summary>
    NumPadEnter = 88,
    /// <summary>Numpad 1 key 小键盘 1 键</summary>
    NumPad1 = 89,
    /// <summary>Numpad 2 key 小键盘 2 键</summary>
    NumPad2 = 90,
    /// <summary>Numpad 3 key 小键盘 3 键</summary>
    NumPad3 = 91,
    /// <summary>Numpad 4 key 小键盘 4 键</summary>
    NumPad4 = 92,
    /// <summary>Numpad 5 key 小键盘 5 键</summary>
    NumPad5 = 93,
    /// <summary>Numpad 6 key 小键盘 6 键</summary>
    NumPad6 = 94,
    /// <summary>Numpad 7 key 小键盘 7 键</summary>
    NumPad7 = 95,
    /// <summary>Numpad 8 key 小键盘 8 键</summary>
    NumPad8 = 96,
    /// <summary>Numpad 9 key 小键盘 9 键</summary>
    NumPad9 = 97,
    /// <summary>Numpad 0 key 小键盘 0 键</summary>
    NumPad0 = 98,
    /// <summary>Numpad decimal point key 小键盘小数点键</summary>
    NumPadDot = 99,
    /// <summary>Backslash key 反斜杠键</summary>
    Backslash = 100,
    /// <summary>Application/Context menu key 应用程序/右键菜单键</summary>
    Application = 101,
    /// <summary>Power key 电源键</summary>
    Power = 102,
    /// <summary>Numpad equals key 小键盘等号键</summary>
    NumPadEquals = 103,
    /// <summary>F13 function key F13 功能键</summary>
    F13 = 104,
    /// <summary>F14 function key F14 功能键</summary>
    F14 = 105,
    /// <summary>F15 function key F15 功能键</summary>
    F15 = 106,
    /// <summary>F16 function key F16 功能键</summary>
    F16 = 107,
    /// <summary>F17 function key F17 功能键</summary>
    F17 = 108,
    /// <summary>F18 function key F18 功能键</summary>
    F18 = 109,
    /// <summary>F19 function key F19 功能键</summary>
    F19 = 110,
    /// <summary>F20 function key F20 功能键</summary>
    F20 = 111,
    /// <summary>F21 function key F21 功能键</summary>
    F21 = 112,
    /// <summary>F22 function key F22 功能键</summary>
    F22 = 113,
    /// <summary>F23 function key F23 功能键</summary>
    F23 = 114,
    /// <summary>F24 function key F24 功能键</summary>
    F24 = 115,
    /// <summary>Numpad comma key 小键盘逗号键</summary>
    NumPadComma = 133,
    /// <summary>Ro key (Japanese) 片假名 Ro 键(日语)</summary>
    Ro = 135,
    /// <summary>Katakana/Hiragana key (Japanese) 片假名/平假名键(日语)</summary>
    KatakanaHiragana = 136,
    /// <summary>Yen key (Japanese) 日元符号键(日语)</summary>
    Yen = 137,
    /// <summary>Henkan key (Japanese conversion) 变换键(日语)</summary>
    Henkan = 138,
    /// <summary>Muhenkan key (Japanese non-conversion) 无变换键(日语)</summary>
    Muhenkan = 139,
    /// <summary>Numpad comma key (PC98) 小键盘逗号键(PC98)</summary>
    NumPadCommaPc98 = 140,
    /// <summary>Hangul/English toggle key (Korean) 韩文/英文切换键(韩语)</summary>
    HangulEnglish = 144,
    /// <summary>Hanja conversion key (Korean) 汉字转换键(韩语)</summary>
    Hanja = 145,
    /// <summary>Katakana key (Japanese) 片假名键(日语)</summary>
    Katakana = 146,
    /// <summary>Hiragana key (Japanese) 平假名键(日语)</summary>
    Hiragana = 147,
    /// <summary>Zenkaku/Hankaku toggle key (Japanese) 全角/半角切换键(日语)</summary>
    ZenkakuHankaku = 148,
    /// <summary>Left Control key 左 Ctrl 键</summary>
    LeftControl = 224,
    /// <summary>Left Shift key 左 Shift 键</summary>
    LeftShift = 225,
    /// <summary>Left Alt key 左 Alt 键</summary>
    LeftAlt = 226,
    /// <summary>Left GUI/Windows/Command key 左 GUI/Windows/Command 键</summary>
    LeftGui = 227,
    /// <summary>Right Control key 右 Ctrl 键</summary>
    RightControl = 228,
    /// <summary>Right Shift key 右 Shift 键</summary>
    RightShift = 229,
    /// <summary>Right Alt key 右 Alt 键</summary>
    RightAlt = 230,
    /// <summary>Right GUI/Windows/Command key 右 GUI/Windows/Command 键</summary>
    RightGui = 231,
}
