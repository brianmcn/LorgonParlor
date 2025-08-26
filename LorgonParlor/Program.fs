open System
open System.Windows

type MainWindow() as this =
    inherit Window()
    let mutable hwndSource = null
    let mutable focus = fun() -> ()
    let panel = new Controls.StackPanel(Width=1400., Height=200., Background=new Media.SolidColorBrush(Color=Media.Color.FromArgb(255uy,50uy,30uy,30uy)))
    let plusMinus = Event<bool>()
    let tw = new ChecklistUI.TrophyWindow(this, plusMinus.Publish)
    let cw = new ChecklistUI.ContraptionWindow(this)
    do
        this.ShowInTaskbar <- true
        this.Title <- "LorgonParlor"
        this.SizeToContent <- SizeToContent.WidthAndHeight
        this.Content <- panel
        this.WindowStartupLocation <- WindowStartupLocation.Manual
        this.Left <- 10.
        this.Top <- 700.
        this.Loaded.Add(fun _ ->
            let f,x = UI.MainPanel(this)
            focus <- f
            panel.Children.Add(x) |> ignore
            tw.Show() |> ignore
            cw.Show() |> ignore
        )
    override this.OnSourceInitialized(e) =
        base.OnSourceInitialized(e)
        let helper = new System.Windows.Interop.WindowInteropHelper(this)
        hwndSource <- System.Windows.Interop.HwndSource.FromHwnd(helper.Handle)
        hwndSource.AddHook(System.Windows.Interop.HwndSourceHook(fun a b c d e -> this.HwndHook(a,b,c,d,&e)))
        this.RegisterHotKey()
    override this.OnClosed(e) =
        if hwndSource <> null then
            hwndSource.RemoveHook(System.Windows.Interop.HwndSourceHook(fun a b c d e -> this.HwndHook(a,b,c,d,&e)))
        hwndSource <- null
        this.UnregisterHotKey()
        base.OnClosed(e)
    member this.RegisterHotKey() =
        let helper = new System.Windows.Interop.WindowInteropHelper(this);
        if(not(HotKey.Winterop.RegisterHotKey(helper.Handle, HotKey.Winterop.HOTKEY_ID, HotKey.Winterop.MOD_NONE, uint32 HotKey.Winterop.VK_NUMPAD0))) then
            failwithf "could not register hotkey"
        if(not(HotKey.Winterop.RegisterHotKey(helper.Handle, HotKey.Winterop.HOTKEY_ID, HotKey.Winterop.MOD_NONE, uint32 HotKey.Winterop.VK_NUMPAD7))) then
            failwithf "could not register hotkey"
        if(not(HotKey.Winterop.RegisterHotKey(helper.Handle, HotKey.Winterop.HOTKEY_ID, HotKey.Winterop.MOD_NONE, uint32 HotKey.Winterop.VK_NUMPAD9))) then
            failwithf "could not register hotkey"
        if(not(HotKey.Winterop.RegisterHotKey(helper.Handle, HotKey.Winterop.HOTKEY_ID, HotKey.Winterop.MOD_NONE, uint32 HotKey.Winterop.VK_ADD))) then
            failwithf "could not register hotkey"
        if(not(HotKey.Winterop.RegisterHotKey(helper.Handle, HotKey.Winterop.HOTKEY_ID, HotKey.Winterop.MOD_NONE, uint32 HotKey.Winterop.VK_SUBTRACT))) then
            failwithf "could not register hotkey"
    member this.UnregisterHotKey() =
        let helper = new System.Windows.Interop.WindowInteropHelper(this)
        HotKey.Winterop.UnregisterHotKey(helper.Handle, HotKey.Winterop.HOTKEY_ID) |> ignore
    member this.HwndHook(_hwnd:IntPtr, msg:int, wParam:IntPtr, lParam:IntPtr, handled:byref<bool>) : IntPtr =
        let WM_HOTKEY = 0x0312
        if msg = WM_HOTKEY && (wParam.ToInt32() = HotKey.Winterop.HOTKEY_ID) then
            //let ctrl_bits = lParam.ToInt32() &&& 0xF
            let key = lParam.ToInt32() >>> 16
            if key = HotKey.Winterop.VK_NUMPAD0 then
                this.WindowState <- WindowState.Normal
                this.Activate() |> ignore
                focus()
            if key = HotKey.Winterop.VK_NUMPAD7 then
                tw.Activate() |> ignore
                cw.Activate() |> ignore
                cw.Inventions(true)
            if key = HotKey.Winterop.VK_NUMPAD9 then
                tw.Activate() |> ignore
                cw.Activate() |> ignore
                cw.Inventions(false)
            if key = HotKey.Winterop.VK_ADD then
                plusMinus.Trigger(true)
            if key = HotKey.Winterop.VK_SUBTRACT then
                plusMinus.Trigger(false)
        IntPtr.Zero

[<STAThread>]
[<EntryPoint>]
let main _argv =
    let app = new Application()
    app.Run(new MainWindow())

