' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : dlgSettings.vb
'  Keterangan: Custom dialog pengaturan. Memuat/menyimpan nilai dari
'              dan ke modul AppSettings.
' =====================================================================

Imports System
Imports System.Windows.Forms

Public Class dlgSettings

    Private Sub dlgSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbSatuan.Items.Clear()
        cmbSatuan.Items.Add("Mbps (bit per detik)")
        cmbSatuan.Items.Add("MB/s (byte per detik)")

        ' Muat nilai saat ini dari AppSettings.
        nudPaket.Value = Math.Max(nudPaket.Minimum, Math.Min(nudPaket.Maximum, AppSettings.JumlahPaketPing))
        nudTimeout.Value = Math.Max(nudTimeout.Minimum, Math.Min(nudTimeout.Maximum, AppSettings.TimeoutMs))
        cmbSatuan.SelectedIndex = CInt(AppSettings.Satuan)
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        ' Terapkan ke AppSettings.
        AppSettings.JumlahPaketPing = CInt(nudPaket.Value)
        AppSettings.TimeoutMs = CInt(nudTimeout.Value)
        AppSettings.Satuan = CType(cmbSatuan.SelectedIndex, SatuanHasil)
        ' DialogResult.OK sudah di-set pada properti tombol.
    End Sub

End Class
