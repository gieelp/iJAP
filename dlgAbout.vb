' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : dlgAbout.vb
'  Keterangan: Mengisi informasi aplikasi dan identitas pengembang.
' =====================================================================

Imports System
Imports System.Reflection
Imports System.Windows.Forms

Public Class dlgAbout

    Private Sub dlgAbout_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim versi = Assembly.GetExecutingAssembly().GetName().Version.ToString()
        lblInfo.Text =
            $"Versi {versi}{vbCrLf}{vbCrLf}" &
            $"Aplikasi desktop untuk uji bandwidth, pemeriksaan keamanan" & vbCrLf &
            $"access point, dan diagnosis Ping/Tracert." & vbCrLf & vbCrLf &
            $"Pengembang : Gilang Gita Purchila" & vbCrLf &
            $"NIM        : 250401010558" & vbCrLf &
            $"Mata Kuliah: Pemrograman Visual (IF 104)" & vbCrLf &
            $"Prodi      : Informatika - Universitas Siber Asia"
    End Sub

End Class
