
open System
open System.Windows.Forms
open SimpleStoreSimulator.UI

[<EntryPoint; STAThread>]
let main _ =

    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let mainForm = MainForm.create ()

    Application.Run(mainForm)

    0
