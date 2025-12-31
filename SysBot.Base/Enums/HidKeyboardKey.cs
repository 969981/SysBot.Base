namespace SysBot.Base;

/// <summary>
/// HID键盘按键枚举 / HID keyboard keys enumeration
/// </summary>
/// <remarks>
/// 定义了标准HID键盘的所有按键代码，基于USB HID规范
/// Defines all key codes for standard HID keyboard, based on USB HID specification
/// </remarks>
public enum HidKeyboardKey
{
    /// <summary>字母A键 / Letter A key</summary>
    A = 4,
    /// <summary>字母B键 / Letter B key</summary>
    B = 5,
    /// <summary>字母C键 / Letter C key</summary>
    C = 6,
    /// <summary>字母D键 / Letter D key</summary>
    D = 7,
    /// <summary>字母E键 / Letter E key</summary>
    E = 8,
    /// <summary>字母F键 / Letter F key</summary>
    F = 9,
    /// <summary>字母G键 / Letter G key</summary>
    G = 10,
    /// <summary>字母H键 / Letter H key</summary>
    H = 11,
    /// <summary>字母I键 / Letter I key</summary>
    I = 12,
    /// <summary>字母J键 / Letter J key</summary>
    J = 13,
    /// <summary>字母K键 / Letter K key</summary>
    K = 14,
    /// <summary>字母L键 / Letter L key</summary>
    L = 15,
    /// <summary>字母M键 / Letter M key</summary>
    M = 16,
    /// <summary>字母N键 / Letter N key</summary>
    N = 17,
    /// <summary>字母O键 / Letter O key</summary>
    O = 18,
    /// <summary>字母P键 / Letter P key</summary>
    P = 19,
    /// <summary>字母Q键 / Letter Q key</summary>
    Q = 20,
    /// <summary>字母R键 / Letter R key</summary>
    R = 21,
    /// <summary>字母S键 / Letter S key</summary>
    S = 22,
    /// <summary>字母T键 / Letter T key</summary>
    T = 23,
    /// <summary>字母U键 / Letter U key</summary>
    U = 24,
    /// <summary>字母V键 / Letter V key</summary>
    V = 25,
    /// <summary>字母W键 / Letter W key</summary>
    W = 26,
    /// <summary>字母X键 / Letter X key</summary>
    X = 27,
    /// <summary>字母Y键 / Letter Y key</summary>
    Y = 28,
    /// <summary>字母Z键 / Letter Z key</summary>
    Z = 29,

    /// <summary>数字1键 / Number 1 key</summary>
    D1 = 30,
    /// <summary>数字2键 / Number 2 key</summary>
    D2 = 31,
    /// <summary>数字3键 / Number 3 key</summary>
    D3 = 32,
    /// <summary>数字4键 / Number 4 key</summary>
    D4 = 33,
    /// <summary>数字5键 / Number 5 key</summary>
    D5 = 34,
    /// <summary>数字6键 / Number 6 key</summary>
    D6 = 35,
    /// <summary>数字7键 / Number 7 key</summary>
    D7 = 36,
    /// <summary>数字8键 / Number 8 key</summary>
    D8 = 37,
    /// <summary>数字9键 / Number 9 key</summary>
    D9 = 38,
    /// <summary>数字0键 / Number 0 key</summary>
    D0 = 39,

    /// <summary>回车键 / Enter/Return key</summary>
    Return = 40,
    /// <summary>ESC键 / Escape key</summary>
    Escape = 41,
    /// <summary>退格键 / Backspace key</summary>
    Backspace = 42,
    /// <summary>Tab键 / Tab key</summary>
    Tab = 43,
    /// <summary>空格键 / Space key</summary>
    Space = 44,
    /// <summary>减号键 / Minus key</summary>
    Minus = 45,
    /// <summary>加号/等号键 / Plus/Equals key</summary>
    Plus = 46,
    /// <summary>左方括号键 / Left bracket key</summary>
    OpenBracket = 47,
    /// <summary>右方括号键 / Right bracket key</summary>
    CloseBracket = 48,
    /// <summary>竖线/反斜杠键 / Pipe/Backslash key</summary>
    Pipe = 49,
    /// <summary>波浪号键 / Tilde key</summary>
    Tilde = 50,
    /// <summary>分号键 / Semicolon key</summary>
    Semicolon = 51,
    /// <summary>引号键 / Quote key</summary>
    Quote = 52,
    /// <summary>反引号键 / Backquote/Grave key</summary>
    Backquote = 53,
    /// <summary>逗号键 / Comma key</summary>
    Comma = 54,
    /// <summary>句号键 / Period key</summary>
    Period = 55,
    /// <summary>斜杠键 / Forward slash key</summary>
    Slash = 56,
    /// <summary>大写锁定键 / Caps lock key</summary>
    CapsLock = 57,

    /// <summary>F1功能键 / F1 function key</summary>
    F1 = 58,
    /// <summary>F2功能键 / F2 function key</summary>
    F2 = 59,
    /// <summary>F3功能键 / F3 function key</summary>
    F3 = 60,
    /// <summary>F4功能键 / F4 function key</summary>
    F4 = 61,
    /// <summary>F5功能键 / F5 function key</summary>
    F5 = 62,
    /// <summary>F6功能键 / F6 function key</summary>
    F6 = 63,
    /// <summary>F7功能键 / F7 function key</summary>
    F7 = 64,
    /// <summary>F8功能键 / F8 function key</summary>
    F8 = 65,
    /// <summary>F9功能键 / F9 function key</summary>
    F9 = 66,
    /// <summary>F10功能键 / F10 function key</summary>
    F10 = 67,
    /// <summary>F11功能键 / F11 function key</summary>
    F11 = 68,
    /// <summary>F12功能键 / F12 function key</summary>
    F12 = 69,

    /// <summary>打印屏幕键 / Print screen key</summary>
    PrintScreen = 70,
    /// <summary>滚动锁定键 / Scroll lock key</summary>
    ScrollLock = 71,
    /// <summary>暂停键 / Pause key</summary>
    Pause = 72,
    /// <summary>插入键 / Insert key</summary>
    Insert = 73,
    /// <summary>Home键 / Home key</summary>
    Home = 74,
    /// <summary>向上翻页键 / Page up key</summary>
    PageUp = 75,
    /// <summary>删除键 / Delete key</summary>
    Delete = 76,
    /// <summary>End键 / End key</summary>
    End = 77,
    /// <summary>向下翻页键 / Page down key</summary>
    PageDown = 78,
    /// <summary>右箭头键 / Right arrow key</summary>
    RightArrow = 79,
    /// <summary>左箭头键 / Left arrow key</summary>
    LeftArrow = 80,
    /// <summary>下箭头键 / Down arrow key</summary>
    DownArrow = 81,
    /// <summary>上箭头键 / Up arrow key</summary>
    UpArrow = 82,

    /// <summary>数字锁定键 / Num lock key</summary>
    NumLock = 83,
    /// <summary>小键盘除号键 / Numpad divide key</summary>
    NumPadDivide = 84,
    /// <summary>小键盘乘号键 / Numpad multiply key</summary>
    NumPadMultiply = 85,
    /// <summary>小键盘减号键 / Numpad subtract key</summary>
    NumPadSubtract = 86,
    /// <summary>小键盘加号键 / Numpad add key</summary>
    NumPadAdd = 87,
    /// <summary>小键盘回车键 / Numpad enter key</summary>
    NumPadEnter = 88,
    /// <summary>小键盘1键 / Numpad 1 key</summary>
    NumPad1 = 89,
    /// <summary>小键盘2键 / Numpad 2 key</summary>
    NumPad2 = 90,
    /// <summary>小键盘3键 / Numpad 3 key</summary>
    NumPad3 = 91,
    /// <summary>小键盘4键 / Numpad 4 key</summary>
    NumPad4 = 92,
    /// <summary>小键盘5键 / Numpad 5 key</summary>
    NumPad5 = 93,
    /// <summary>小键盘6键 / Numpad 6 key</summary>
    NumPad6 = 94,
    /// <summary>小键盘7键 / Numpad 7 key</summary>
    NumPad7 = 95,
    /// <summary>小键盘8键 / Numpad 8 key</summary>
    NumPad8 = 96,
    /// <summary>小键盘9键 / Numpad 9 key</summary>
    NumPad9 = 97,
    /// <summary>小键盘0键 / Numpad 0 key</summary>
    NumPad0 = 98,
    /// <summary>小键盘小数点键 / Numpad decimal point key</summary>
    NumPadDot = 99,

    /// <summary>反斜杠键（非美式键盘） / Backslash key (non-US keyboard)</summary>
    Backslash = 100,
    /// <summary>应用程序键 / Application/Menu key</summary>
    Application = 101,
    /// <summary>电源键 / Power key</summary>
    Power = 102,
    /// <summary>小键盘等号键 / Numpad equals key</summary>
    NumPadEquals = 103,

    /// <summary>F13功能键 / F13 function key</summary>
    F13 = 104,
    /// <summary>F14功能键 / F14 function key</summary>
    F14 = 105,
    /// <summary>F15功能键 / F15 function key</summary>
    F15 = 106,
    /// <summary>F16功能键 / F16 function key</summary>
    F16 = 107,
    /// <summary>F17功能键 / F17 function key</summary>
    F17 = 108,
    /// <summary>F18功能键 / F18 function key</summary>
    F18 = 109,
    /// <summary>F19功能键 / F19 function key</summary>
    F19 = 110,
    /// <summary>F20功能键 / F20 function key</summary>
    F20 = 111,
    /// <summary>F21功能键 / F21 function key</summary>
    F21 = 112,
    /// <summary>F22功能键 / F22 function key</summary>
    F22 = 113,
    /// <summary>F23功能键 / F23 function key</summary>
    F23 = 114,
    /// <summary>F24功能键 / F24 function key</summary>
    F24 = 115,

    /// <summary>小键盘逗号键 / Numpad comma key</summary>
    NumPadComma = 133,

    /// <summary>日文Ro键 / Japanese Ro key</summary>
    Ro = 135,
    /// <summary>日文片假名/平假名键 / Japanese Katakana/Hiragana key</summary>
    KatakanaHiragana = 136,
    /// <summary>日文Yen键 / Japanese Yen key</summary>
    Yen = 137,
    /// <summary>日文Henkan键（转换） / Japanese Henkan key (Convert)</summary>
    Henkan = 138,
    /// <summary>日文Muhenkan键（无转换） / Japanese Muhenkan key (No convert)</summary>
    Muhenkan = 139,
    /// <summary>PC98小键盘逗号键 / PC98 numpad comma key</summary>
    NumPadCommaPc98 = 140,

    /// <summary>韩文/英文切换键 / Korean/English toggle key</summary>
    HangulEnglish = 144,
    /// <summary>韩文汉字键 / Korean Hanja key</summary>
    Hanja = 145,
    /// <summary>日文片假名键 / Japanese Katakana key</summary>
    Katakana = 146,
    /// <summary>日文平假名键 / Japanese Hiragana key</summary>
    Hiragana = 147,
    /// <summary>日文全角/半角切换键 / Japanese Zenkaku/Hankaku toggle key</summary>
    ZenkakuHankaku = 148,

    /// <summary>左Ctrl键 / Left control key</summary>
    LeftControl = 224,
    /// <summary>左Shift键 / Left shift key</summary>
    LeftShift = 225,
    /// <summary>左Alt键 / Left alt key</summary>
    LeftAlt = 226,
    /// <summary>左GUI键（Windows/Command） / Left GUI key (Windows/Command)</summary>
    LeftGui = 227,
    /// <summary>右Ctrl键 / Right control key</summary>
    RightControl = 228,
    /// <summary>右Shift键 / Right shift key</summary>
    RightShift = 229,
    /// <summary>右Alt键 / Right alt key</summary>
    RightAlt = 230,
    /// <summary>右GUI键（Windows/Command） / Right GUI key (Windows/Command)</summary>
    RightGui = 231,
}
