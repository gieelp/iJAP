' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : ScreenshotTool.vb
'  Keterangan: Membuat gambar dokumentasi dari UI asli aplikasi memakai
'              DrawToBitmap. Dijalankan dengan argumen:  iJAP --shots <folder>
'              Tidak memengaruhi jalannya aplikasi secara normal.
' =====================================================================

Imports System
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Windows.Forms

Public Module ScreenshotTool

    Public Sub Jalankan(folder As String)
        Directory.CreateDirectory(folder)

        ' --- Jendela utama: tiga tab ---
        Dim f As New frmMain() With {
            .ScreenshotMode = True,
            .StartPosition = FormStartPosition.Manual,
            .Location = New Point(-3000, -3000),
            .ShowInTaskbar = False
        }
        f.Show()
        Application.DoEvents()
        f.IsiContohData()
        Application.DoEvents()

        Dim nama = {"app-tab1-bandwidth.png", "app-tab2-keamanan.png", "app-tab3-ping.png"}
        For i As Integer = 0 To 2
            f.PilihTab(i)
            Application.DoEvents()
            Threading.Thread.Sleep(200)
            Application.DoEvents()
            Simpan(f, Path.Combine(folder, nama(i)))
        Next
        f.Close()

        ' --- dlgSettings ---
        Dim s As New dlgSettings() With {
            .StartPosition = FormStartPosition.Manual,
            .Location = New Point(-3000, -3000),
            .ShowInTaskbar = False
        }
        s.Show()
        Application.DoEvents()
        Threading.Thread.Sleep(150)
        Application.DoEvents()
        Simpan(s, Path.Combine(folder, "dlg-settings.png"))
        s.Close()

        ' --- dlgAbout ---
        Dim a As New dlgAbout() With {
            .StartPosition = FormStartPosition.Manual,
            .Location = New Point(-3000, -3000),
            .ShowInTaskbar = False
        }
        a.Show()
        Application.DoEvents()
        Threading.Thread.Sleep(150)
        Application.DoEvents()
        Simpan(a, Path.Combine(folder, "dlg-about.png"))
        a.Close()

        Console.WriteLine("Gambar tersimpan di: " & folder)
    End Sub

    Private Sub Simpan(f As Form, path As String)
        Using bmp As New Bitmap(Math.Max(1, f.Width), Math.Max(1, f.Height))
            f.DrawToBitmap(bmp, New Rectangle(0, 0, bmp.Width, bmp.Height))
            bmp.Save(path, ImageFormat.Png)
        End Using
    End Sub

End Module
