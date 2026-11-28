Imports System.Windows.Forms

''' <summary>Starts the Niraml V2 shell.</summary>
Friend Module Program
    <STAThread>
    Friend Sub Main()
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New MainShell())
    End Sub
End Module
