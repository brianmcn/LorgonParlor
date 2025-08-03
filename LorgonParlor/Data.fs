module Data

let data = RawData.rawData

(*
let mutable data = null

let clean(s:string) =
    s.ToCharArray() |> Array.filter (fun c -> System.Char.IsLetter(c) || c='.' || c=' ') |> (fun a -> new System.String(a))

let LoadData() =
    let lines = System.IO.File.ReadAllLines("""C:\Users\Brian\Desktop\Blue Prince Data Spreadsheet - Parlor Puzzles.tsv""")
    let sansHeader = lines.[1..]
    data <- [|
        for line in sansHeader do
            let parts = line.Split([|'\t'|])
            let color = 
                if parts.[0] = "1" then "BLUE"
                elif parts.[0] = "2" then "WHITE"
                elif parts.[0] = "3" then "BLACK"
                else failwith "bad input data"
            yield color, parts.[1], parts.[2], parts.[3], clean parts.[1], clean parts.[2], clean parts.[3]
    |]

let SaveDataAsFSharp() =
    let lines = [|
        yield "module RawData"
        yield "let rawData = [|"
        for a,b,c,d,e,f,g in data do
            yield sprintf "    \"\"\"%s\"\"\",\"\"\"%s\"\"\",\"\"\"%s\"\"\",\"\"\"%s\"\"\",\"\"\"%s\"\"\",\"\"\"%s\"\"\",\"\"\"%s\"\"\"" a b c d e f g
        yield "|]"
    |]
    System.IO.File.WriteAllLines("RawData.fs", lines)
*)

let MatchFirstLettersOfWhiteLabel(s:string) =
    try
        if System.String.IsNullOrEmpty(s) then 
            data
        else
        let s = s.ToUpper()
        let regex = 
            let sb = new System.Text.StringBuilder("^")
            for i = 0 to s.Length-2 do
                sb.Append s.[i] |> ignore
                sb.Append """\w*?\.?\s+""" |> ignore
            sb.Append s.[s.Length-1] |> ignore
            new System.Text.RegularExpressions.Regex(sb.ToString())
        data |> Array.filter (fun (_r,_a,_b,_c,_d,e,_f) -> regex.IsMatch(e))
    with e ->
        printfn "ERROR: %s" (e.ToString())
        data

let Tree() =    // TODO, this doesn't deal with non-uniques, e.g "TBBIF" does not resolve white clues and is not printed at all
    let mutable n = 0
    let rec Tree(ss:string, nl:char) =
        let s = ss + nl.ToString()
        let r = MatchFirstLettersOfWhiteLabel(s)
        let r = r |> Seq.map (fun (a,_,_,_,_,_,_) -> a) |> Set.ofSeq
        if r.Count = 1 then
            printfn "%10s %s" r.MinimumElement s
            n <- n + 1
        elif r.Count > 1 then
            Tree(s, 'A')
        if nl <> 'Z' then
            Tree(ss, char(int nl + 1))
    Tree("",'A')
    printfn "%d entries" n
