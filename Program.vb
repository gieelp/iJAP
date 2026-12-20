' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : Program.vb
'  Keterangan: Titik masuk aplikasi (entry point).
' =====================================================================

Imports System
Imports System.Windows.Forms

Namespace Global.iJAP

    Friend Module Program

        <STAThread>
        Sub Main()
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)

            ' Mode pembuatan gambar dokumentasi:  iJAP --shots <folder>
            Dim args = Environment.GetCommandLineArgs()
            Dim idx = Array.FindIndex(args, Function(a) a.Equals("--shots", StringComparison.OrdinalIgnoreCase))
            If idx >= 0 Then
                Dim folder = If(idx + 1 < args.Length, args(idx + 1), "shots")
                ScreenshotTool.Jalankan(folder)
                Return
            End If

            Application.Run(New frmMain())
        End Sub

    End Module

End Namespace
