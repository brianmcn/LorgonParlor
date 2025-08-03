module HotKey

module Winterop =
    open System
    open System.Runtime.InteropServices
    // hotkeys
    let VK_RETURN = 0x0D
    //let VK_F5 = 0x74
    //let VK_F10 = 0x79
    let VK_NUMPAD0 = 0x60
    let VK_NUMPAD1 = 0x61
    let VK_NUMPAD2 = 0x62
    let VK_NUMPAD3 = 0x63
    let VK_NUMPAD4 = 0x64
    let VK_NUMPAD5 = 0x65
    let VK_NUMPAD6 = 0x66
    let VK_NUMPAD7 = 0x67
    let VK_NUMPAD8 = 0x68
    let VK_NUMPAD9 = 0x69
    let VK_MULTIPLY = 0x6A
    let VK_ADD = 0x6B
    //let VK_SEPARATOR = 0x6C
    let VK_SUBTRACT = 0x6D
    let VK_DECIMAL = 0x6E
    let VK_DIVIDE = 0x6F
    let MOD_NONE    = 0x00u
    let MOD_ALT     = 0x01u  // Either ALT key must be held down.
    let MOD_CONTROL = 0x02u  // Either CTRL key must be held down.
    let MOD_SHIFT   = 0x04u  // Either SHIFT key must be held do
    [<DllImport("User32.dll")>]
    extern bool RegisterHotKey(IntPtr hWnd,int id,uint32 fsModifiers,uint32 vk)
    [<DllImport("User32.dll")>]
    extern bool UnregisterHotKey(IntPtr hWnd,int id)
    let HOTKEY_ID = 9000
    // windows
    [<DllImport("kernel32.dll")>]
    extern IntPtr GetConsoleWindow()
    [<DllImport("user32.dll")>]
    extern bool ShowWindow(IntPtr hWnd, int nCmdShow)
    let SW_HIDE = 0
    let SW_SHOW = 5
    let SW_MINIMIZE = 6
    [<DllImport("user32.dll")>]
    extern IntPtr SetActiveWindow(IntPtr hWnd)
