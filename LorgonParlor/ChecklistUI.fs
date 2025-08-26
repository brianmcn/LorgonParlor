module ChecklistUI

open System.Windows
open System.Windows.Controls
open System.Windows.Media

let writeWindow(this:Window, file) =
    let renderTargetBitmap = new Imaging.RenderTargetBitmap(int this.Width, int this.Height, 96, 96, PixelFormats.Pbgra32)
    renderTargetBitmap.Render(this)
    let pngEncoder = new Imaging.PngBitmapEncoder()
    pngEncoder.Frames.Add(Imaging.BitmapFrame.Create(renderTargetBitmap))
    try
        use fileStream = new System.IO.FileStream(file, System.IO.FileMode.Create)
        pngEncoder.Save(fileStream)
    with e ->
        printfn "Error: %s" (e.ToString())


type TrophyWindow(parent,plusMinus:IEvent<bool>) as this =
    inherit Window()
    let grid = UI.makeGrid(8,1,160,65)
    let changed = new Event<unit>()
    let fireChanged() =
        async {
            do! Async.Sleep(100)
            Application.Current.Dispatcher.Invoke(fun() -> changed.Trigger())
        } |> Async.Start
    let activateAndFocus() =
        this.WindowState <- WindowState.Normal
        this.Activate() |> ignore
        grid.Focus() |> ignore
    let mkTxtCore(txt) = 
        let fg,bg,fs,ha = Brushes.Gray, Brushes.DarkRed, 24., HorizontalAlignment.Center
        let tb = new TextBox(Text=txt, Foreground=fg, Background=bg, BorderThickness=Thickness(1.,0.,0.,0.), BorderBrush=Brushes.Black, FontSize=float fs, FontWeight=FontWeights.Bold,
                       HorizontalContentAlignment=ha, VerticalContentAlignment=VerticalAlignment.Center, IsReadOnly=true, IsHitTestVisible=false)
        let dp = new DockPanel(LastChildFill=true, Background=Brushes.Black)
        dp.Children.Add(tb) |> ignore
        dp,tb
    let mkTxt(txt) =
        let dp,tb = mkTxtCore(txt)
        let mutable green = false
        dp.PreviewMouseDown.Add(fun _ ->
            green <- not green
            if green then
                tb.Foreground <- Brushes.DarkGray
                tb.Background <- Brushes.Green
            else
                tb.Foreground <- Brushes.Gray
                tb.Background <- Brushes.DarkRed
            fireChanged()
        )
        dp
#if TIMER    
    let timerDp,timerTb = mkTxtCore("0:00:00")
    let mutable StartTime = System.DateTime.Now
#endif
    let init() =
        let throne = true
        if throne then
            UI.gridAdd(grid, mkTxt("Chess Rook\nand King"),  0, 0)
            UI.gridAdd(grid, mkTxt("First\nRoom 46"),           1, 0)
            UI.gridAdd(grid, mkTxt("Cursed\nCoffers"),          2, 0)
            UI.gridAdd(grid, mkTxt("Powered\nLab"),             3, 0)
            UI.gridAdd(grid, mkTxt("Treasure\nTrove"),          4, 0)
            UI.gridAdd(grid, mkTxt("Observe\nClock"),           5, 0)
            UI.gridAdd(grid, mkTxt("Get\nScepter"),             6, 0)
        else
            UI.gridAdd(grid, mkTxt("Speed? &\nInheritance"), 0, 0)
    //        UI.gridAdd(grid, mkTxt("Cursed &\nInheritance"), 0, 0)
            UI.gridAdd(grid, mkTxt("Room 8\n(Gallery)"),     1, 0)
            UI.gridAdd(grid, mkTxt("Full\nHouse"),           2, 0)
            UI.gridAdd(grid, mkTxt("Invention\n(Workshop)"), 3, 0)
            UI.gridAdd(grid, mkTxt("Diploma\n(Classroom)"),  4, 0)
            UI.gridAdd(grid, mkTxt("Logic\n(Parlor)"),       5, 0)
            UI.gridAdd(grid, mkTxt("Wealth\n(Showroom)"),    6, 0)
#if TIMER
        UI.gridAdd(grid, timerDp,                        7, 0)
        timerTb.Background <- Brushes.Black
        timerTb.FontSize <- 32.
        timerDp.PreviewMouseDown.Add(fun _ ->
            let result = MessageBox.Show("Reset the timer?", "Reset", MessageBoxButton.YesNo, MessageBoxImage.Question)
            if result = MessageBoxResult.Yes then
                StartTime <- System.DateTime.Now
        )
#else
        let conservatoryCountPanel, conservatoryCountTxt = mkTxtCore("Conserv: 0")
        conservatoryCountTxt.FontSize <- 28.
        conservatoryCountTxt.VerticalAlignment <- VerticalAlignment.Bottom
        conservatoryCountTxt.Foreground <- Brushes.White
        conservatoryCountTxt.Background <- Brushes.Black
        UI.gridAdd(grid, conservatoryCountPanel, 7, 0)
        let mutable c = 0
        plusMinus.Add(fun b ->
            c <- c + (if b then 1 else -1)
            conservatoryCountTxt.Text <- sprintf "Conserv: %d" c
            fireChanged()
            )
#endif
        changed.Publish.Add(fun _ -> writeWindow(this,"""C:\Users\Brian\Desktop\OBSextra\TrophyWindow.png"""))
    do
        this.Background <- Brushes.Black
        grid.Opacity <- 0.8   // whole thing was too bright
        init()
        this.ShowInTaskbar <- true
        this.Title <- "Trophies"
        this.SizeToContent <- SizeToContent.WidthAndHeight
        this.Content <- grid
        //this.Owner <- parent
        this.WindowStartupLocation <- WindowStartupLocation.Manual
        this.Left <- 10.
        this.Top <- 400.
        this.Loaded.Add(fun _ ->
            activateAndFocus()
            fireChanged()
#if TIMER
            let dt = new Threading.DispatcherTimer()
            dt.Interval <- System.TimeSpan.FromSeconds(1)
            dt.Start()
            dt.Tick.Add(fun _ ->
                let elapsed = System.DateTime.Now - StartTime
                timerTb.Text <- elapsed.ToString("h\\:mm\\:ss")
            )
#endif
        )

type ContraptionWindow(parent) as this =
    inherit Window()
    let changed = new Event<unit>()
    let fireChanged() =
        async {
            do! Async.Sleep(100)
            Application.Current.Dispatcher.Invoke(fun() -> changed.Trigger())
        } |> Async.Start
    let W,H = 135., 96.
    let inventionsGrid = UI.makeGrid(1,8,int W,int H)
    let upgradesGrid = UI.makeGrid(1,16,int W,int H / 2)
    let mutable showInventions = true
    let activateAndFocus() =
        this.WindowState <- WindowState.Normal
        this.Activate() |> ignore
        if showInventions then
            inventionsGrid.Focus() |> ignore
        else
            upgradesGrid.Focus() |> ignore
    let mkIcon(txt) = 
        let bitmap = new Imaging.BitmapImage()
        bitmap.BeginInit()
        bitmap.UriSource <- new System.Uri("file:///C:/Users/Brian/source/repos/LorgonParlor/LorgonParlor/bin/Release/net48/" + txt + ".png")
        bitmap.EndInit()
        let img = new Image(Source=bitmap, Width=W, Height=H)
        let dp = new DockPanel(Width=W, Height=H, Background=Brushes.DarkRed, Opacity=0.5)
        let c = new Canvas(Width=W, Height=H)
        c.Children.Add(img) |> ignore
        c.Children.Add(dp) |> ignore
        let mutable green = false
        dp.PreviewMouseDown.Add(fun _ ->
            green <- not green
            if green then
                dp.Background <- Brushes.Green
            else
                dp.Background <- Brushes.DarkRed
            fireChanged()
        )
        c
    let mkTxtCore(txt) = 
        let fg,bg,fs,ha = Brushes.Gray, Brushes.DarkRed, 18., HorizontalAlignment.Left
        let tb = new TextBox(Text=txt, Foreground=fg, Background=bg, BorderThickness=Thickness(0.,1.,0.,0.), BorderBrush=Brushes.Black, FontSize=float fs, FontWeight=FontWeights.Bold,
                       HorizontalContentAlignment=ha, VerticalContentAlignment=VerticalAlignment.Center, IsReadOnly=true, IsHitTestVisible=false)
        let dp = new DockPanel(LastChildFill=true, Background=Brushes.Black)
        dp.Children.Add(tb) |> ignore
        dp,tb
    let mkTxt(txt) =
        let dp,tb = mkTxtCore(txt)
        let mutable green = false
        dp.PreviewMouseDown.Add(fun _ ->
            green <- not green
            if green then
                tb.Foreground <- Brushes.DarkGray
                tb.Background <- Brushes.Green
            else
                tb.Foreground <- Brushes.Gray
                tb.Background <- Brushes.DarkRed
            fireChanged()
        )
        dp
    let init() =
        UI.gridAdd(inventionsGrid, mkIcon("ConPH"),  0, 0)
        UI.gridAdd(inventionsGrid, mkIcon("ConDS"),  0, 1)
        UI.gridAdd(inventionsGrid, mkIcon("ConJH"),  0, 2)
        UI.gridAdd(inventionsGrid, mkIcon("ConDR"),  0, 3)
        UI.gridAdd(inventionsGrid, mkIcon("ConBG"),  0, 4)
        UI.gridAdd(inventionsGrid, mkIcon("ConPSA"), 0, 5)
        UI.gridAdd(inventionsGrid, mkIcon("ConEM"),  0, 6)
        UI.gridAdd(inventionsGrid, mkIcon("ConLP"),  0, 7)
        UI.gridAdd(upgradesGrid, mkTxt("Upgrade Disks"),  0, 0)
        UI.gridAdd(upgradesGrid, mkTxt("Garage\nCar Trunk"),  0, 1)
        UI.gridAdd(upgradesGrid, mkTxt("Office"),  0, 2)
        UI.gridAdd(upgradesGrid, mkTxt("Morning\nRoom"),  0, 3)
        UI.gridAdd(upgradesGrid, mkTxt("Torch Room"),  0, 4)
        UI.gridAdd(upgradesGrid, mkTxt("Her\nLadyship"),  0, 5)
        UI.gridAdd(upgradesGrid, mkTxt("Great Hall"),  0, 6)
        UI.gridAdd(upgradesGrid, mkTxt("Foundation\nBelow"),  0, 7)
        UI.gridAdd(upgradesGrid, mkTxt("TradingPost"),  0, 8)
        UI.gridAdd(upgradesGrid, mkTxt("Tomb\nCandles"),  0, 9)
        UI.gridAdd(upgradesGrid, mkTxt("Lost&Found"),  0, 10)
        UI.gridAdd(upgradesGrid, mkTxt("Patio\nArchives"),  0, 11)
        UI.gridAdd(upgradesGrid, mkTxt("Vault 304"),  0, 12)
        UI.gridAdd(upgradesGrid, mkTxt("Mechanarium"),  0, 13)
        UI.gridAdd(upgradesGrid, mkTxt("Freezer"),  0, 14)
        UI.gridAdd(upgradesGrid, mkTxt("Other"),  0, 15)
        changed.Publish.Add(fun _ -> writeWindow(this,"""C:\Users\Brian\Desktop\OBSextra\InventionWindow.png"""))
    do
        init()
        this.ShowInTaskbar <- true
        this.Title <- "Inventions"
        this.SizeToContent <- SizeToContent.WidthAndHeight
        this.Content <- inventionsGrid
        //this.Owner <- parent
        this.WindowStartupLocation <- WindowStartupLocation.Manual
        this.Left <- 1400.
        this.Top <- 16.
        this.Loaded.Add(fun _ ->
            activateAndFocus()
            fireChanged()
        )
    member this.Inventions(b) =
        showInventions <- b
        if b then
            this.Content <- inventionsGrid
        else
            this.Content <- upgradesGrid
        fireChanged()



