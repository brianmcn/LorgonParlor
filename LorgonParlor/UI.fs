module UI

open System.Windows
open System.Windows.Controls
open System.Windows.Media

////////////////////////////////////////////

let gridAdd(g:Grid, x, c, r) =
    g.Children.Add(x) |> ignore
    Grid.SetColumn(x, c)
    Grid.SetRow(x, r)
let makeGrid(nc, nr, cw, rh) =
    let grid = new Grid()
    for i = 0 to nc-1 do
        let w = if cw = -1 then GridLength.Auto else GridLength(float cw)
        grid.ColumnDefinitions.Add(new ColumnDefinition(Width=w))
    for i = 0 to nr-1 do
        let h = if rh = -1 then GridLength.Auto else GridLength(float rh)
        grid.RowDefinitions.Add(new RowDefinition(Height=h))
    grid

////////////////////////////////////////////

let BLUECOLOR = new SolidColorBrush(Color.FromRgb(0x00uy, 0x55uy, 0xC1uy))
let CONTRASTCOLOR = new SolidColorBrush(Color.FromRgb(0xDDuy, 0x80uy, 0x00uy))

let MainPanel(w:Window) =
    let sp = new StackPanel(Orientation=Orientation.Vertical)
    let topGrid = makeGrid(7, 1, 200, 50)
    let mkTxt(txt,fg,bg,fs,ha) = 
        new TextBox(Text=txt, Foreground=fg, Background=bg, BorderThickness=Thickness 1., FontSize=float fs, FontWeight=FontWeights.Bold,
                    HorizontalContentAlignment=ha, VerticalContentAlignment=VerticalAlignment.Center)
    let matchCount = mkTxt("", Brushes.Gray, Brushes.Transparent, 20, HorizontalAlignment.Center)
    let matchBreakdown = mkTxt("", Brushes.Gray, Brushes.Transparent, 12, HorizontalAlignment.Right)
    let instructions = mkTxt("Type the first letters of\nthe WHITE clue here:",  Brushes.White, Brushes.Transparent, 16, HorizontalAlignment.Right)
    let Search = Data.MatchFirstLettersOfWhiteLabel  // ensure this matches line above
    instructions.Padding <- Thickness(0.,0.,8.,0.)
    let input = mkTxt("",Brushes.Black, Brushes.Gray, 20, HorizontalAlignment.Left)
    input.Padding <- Thickness(8.,0.,0.,0.)
    input.CharacterCasing <- CharacterCasing.Upper
    let blue  = mkTxt("BLUE",  Brushes.Gray, Brushes.Transparent, 20, HorizontalAlignment.Center)
    let white = mkTxt("WHITE", Brushes.Gray, Brushes.Transparent, 20, HorizontalAlignment.Center)
    let black = mkTxt("BLACK", Brushes.Gray, Brushes.Transparent, 20, HorizontalAlignment.Center)
    blue. BorderThickness <- Thickness 4.
    white.BorderThickness <- Thickness 4.
    black.BorderThickness <- Thickness 4.
    gridAdd(topGrid, matchCount, 0, 0)
    gridAdd(topGrid, matchBreakdown, 1, 0)
    gridAdd(topGrid, instructions, 2, 0)
    gridAdd(topGrid, input, 3, 0)
    gridAdd(topGrid, blue,  4, 0)
    gridAdd(topGrid, white, 5, 0)
    gridAdd(topGrid, black, 6, 0)

    let bottomGrid = makeGrid(4, 3, 445, 50)
    bottomGrid.ColumnDefinitions.[0].Width <- GridLength 65.
    let txts = Array2D.init 4 3 (fun c _ -> mkTxt("", (if c=0 then CONTRASTCOLOR else Brushes.White), Brushes.Transparent, 12, 
                                                            if c=0 then HorizontalAlignment.Center else HorizontalAlignment.Left))
    for r = 0 to 2 do
        for c = 0 to 3 do
            gridAdd(bottomGrid, txts.[c,r], c, r)

    sp.Children.Add(topGrid) |> ignore
    sp.Children.Add(bottomGrid) |> ignore

    let highlight(s) =
        blue .Foreground <- Brushes.Gray
        white.Foreground <- Brushes.Gray
        black.Foreground <- Brushes.Gray
        blue .Background <- Brushes.Transparent
        white.Background <- Brushes.Transparent
        black.Background <- Brushes.Transparent
        blue .BorderBrush <- Brushes.Red
        white.BorderBrush <- Brushes.Red
        black.BorderBrush <- Brushes.Red
        if s = "BLUE" then
            blue.Foreground <- Brushes.Black
            blue.Background <- BLUECOLOR
            blue.BorderBrush <- Brushes.Lime
        if s = "WHITE" then
            white.Foreground <- Brushes.Black
            white.Background <- Brushes.White
            white.BorderBrush <- Brushes.Lime
        elif s = "BLACK" then
            black.Foreground <- Brushes.White
            black.Background <- Brushes.Black
            black.BorderBrush <- Brushes.Lime
    let fix(s:string) = s.Replace('.', '\n')
    let change() =
        let r = Search(input.Text)
        matchCount.Text <- sprintf "%d match%s" r.Length (if r.Length = 1 then "" else "es")
        if r.Length = 0 then
            highlight("")
            matchBreakdown.Text <- ""
        else
            matchBreakdown.Text <-
                let blueC  = r |> Array.filter (fun (s,_,_,_,_,_,_) -> s="BLUE")  |> Array.length
                let whiteC = r |> Array.filter (fun (s,_,_,_,_,_,_) -> s="WHITE") |> Array.length
                let blackC = r |> Array.filter (fun (s,_,_,_,_,_,_) -> s="BLACK") |> Array.length
                let pct n = int( (float n / float r.Length) * 100. + 0.5)
                sprintf "BLUE %3d%%\nWHITE %3d%%\nBLACK %3d%%" (pct blueC) (pct whiteC) (pct blackC)
            let first,_,_,_,_,_,_ = r.[0]
            if r |> Array.forall (fun (s,_,_,_,_,_,_) -> s=first) then
                highlight(first)
            else
                highlight("")
        for i = 0 to 2 do
            if i < r.Length then
                let s,a,b,c,_,_,_ = r.[i]
                txts.[0,i].Text <- s
                if s = "BLUE" then
                    txts.[0,i].Background <- BLUECOLOR
                elif s = "WHITE" then
                    txts.[0,i].Background <- Brushes.White
                elif s = "BLACK" then
                    txts.[0,i].Background <- Brushes.Black
                else
                    failwith "bad show data"
                txts.[1,i].Text <- fix a
                txts.[2,i].Text <- fix b
                txts.[3,i].Text <- fix c
            else
                txts.[0,i].Background <- Brushes.Transparent
                txts.[0,i].Text <- ""
                txts.[1,i].Text <- ""
                txts.[2,i].Text <- ""
                txts.[3,i].Text <- ""
    input.TextChanged.Add(fun _ -> change())
    input.KeyDown.Add(fun e ->
        if e.Key = Input.Key.Enter then
            w.WindowState <- WindowState.Minimized
            input.Text <- ""
            e.Handled <- true
    )
    let f() = 
        change()
        input.Focus() |> ignore
    input.Loaded.Add(fun _ -> f())
    f,sp
