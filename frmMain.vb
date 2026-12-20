' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : frmMain.vb
'  Keterangan: Logika jendela utama & event handler (Button, Menu,
'              RadioButton, MessageBox, custom dialog).
' =====================================================================

Imports System
Imports System.IO
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms

Public Class frmMain

    ' --- Konstanta (ambang kualitas & faktor konversi) ---
    Private Const BITS_PER_BYTE As Integer = 8
    Private Const BATAS_BAIK As Double = 50     ' >= 50 Mbps -> Baik
    Private Const BATAS_SEDANG As Double = 10   ' >= 10 Mbps -> Sedang

    ' --- Variabel status ---
    Private wilayah As ServerRegion = ServerRegion.DalamNegeri
    Private sedangProses As Boolean = False
    Private ctsAktif As CancellationTokenSource

    ' Mode tangkapan layar (menekan dialog konfirmasi saat membuat gambar dokumentasi).
    Public Property ScreenshotMode As Boolean = False

    ' --- Mesin logika ---
    Private ReadOnly tester As New BandwidthTester()
    Private ReadOnly apChecker As New ApSecurityChecker()
    Private ReadOnly diag As New NetDiagnostics()

    ' --- Penyimpanan hasil terakhir (untuk Simpan Hasil) ---
    Private hasilBwTerakhir As String = ""
    Private hasilApTerakhir As String = ""
    Private hasilPingTerakhir As String = ""

    ' =================================================================
    '  LOAD
    ' =================================================================
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbPerintah.Items.Clear()
        cmbPerintah.Items.AddRange(New Object() {"Ping", "Tracert"})
        cmbPerintah.SelectedIndex = 0
        lblStatus.Text = "Siap"

        ' Contoh perhitungan (variabel, konstanta, operator) -> tampil di Output/Debug
        Diagnostics.Debug.WriteLine("[iJAP] Contoh perhitungan: " & ContohPerhitungan.Jalankan())
    End Sub

    ' =================================================================
    '  EVENT: RadioButton pilihan server (CheckedChanged)
    ' =================================================================
    Private Sub rbDalamNegeri_CheckedChanged(sender As Object, e As EventArgs) Handles rbDalamNegeri.CheckedChanged
        If rbDalamNegeri.Checked Then wilayah = ServerRegion.DalamNegeri
    End Sub

    Private Sub rbAsia_CheckedChanged(sender As Object, e As EventArgs) Handles rbAsia.CheckedChanged
        If rbAsia.Checked Then wilayah = ServerRegion.Asia
    End Sub

    Private Sub rbGlobal_CheckedChanged(sender As Object, e As EventArgs) Handles rbGlobal.CheckedChanged
        If rbGlobal.Checked Then wilayah = ServerRegion.[Global]
    End Sub

    ' =================================================================
    '  EVENT: btnMulaiUji.Click -> Uji Bandwidth
    ' =================================================================
    Private Async Sub btnMulaiUji_Click(sender As Object, e As EventArgs) Handles btnMulaiUji.Click
        If sedangProses Then Return

        MulaiProses("Menguji bandwidth ke " & NamaWilayah(wilayah) & "...")
        pbUji.Value = 0
        lblLatency.Text = "-" : lblDownload.Text = "-" : lblUpload.Text = "-" : lblKategori.Text = "-"

        Dim progress As New Progress(Of Integer)(Sub(p) pbUji.Value = Math.Max(0, Math.Min(100, p)))
        Try
            Dim r = Await tester.RunAsync(wilayah, progress, ctsAktif.Token)

            lblLatency.Text = If(r.LatencyMs >= 0, r.LatencyMs & " ms", "tidak terukur")
            lblDownload.Text = FormatKecepatan(r.DownloadMbps)
            lblUpload.Text = If(r.UploadMbps > 0, FormatKecepatan(r.UploadMbps), "tidak terukur")

            Dim kategori = HitungKategori(r.DownloadMbps)
            lblKategori.Text = kategori
            lblKategori.ForeColor = WarnaKategori(kategori)

            hasilBwTerakhir =
                $"=== UJI BANDWIDTH ==={vbCrLf}" &
                $"Server   : {r.NamaServer}{vbCrLf}" &
                $"Latency  : {lblLatency.Text}{vbCrLf}" &
                $"Download : {lblDownload.Text}{vbCrLf}" &
                $"Upload   : {lblUpload.Text}{vbCrLf}" &
                $"Kualitas : {kategori}{vbCrLf}"

            ' MessageBox INFORMASI: ringkasan hasil
            MessageBox.Show(
                $"Server: {r.NamaServer}{vbCrLf}" &
                $"Download: {lblDownload.Text}{vbCrLf}" &
                $"Upload: {lblUpload.Text}{vbCrLf}" &
                $"Latency: {lblLatency.Text}{vbCrLf}{vbCrLf}" &
                $"Kualitas koneksi: {kategori}",
                "Ringkasan Uji Bandwidth", MessageBoxButtons.OK, MessageBoxIcon.Information)

            lblStatus.Text = "Uji bandwidth selesai - " & kategori
        Catch ex As OperationCanceledException
            lblStatus.Text = "Uji dibatalkan"
        Catch ex As Exception
            ' MessageBox PERINGATAN: kegagalan proses
            MessageBox.Show("Uji bandwidth gagal: " & ex.Message &
                            vbCrLf & "Pastikan komputer terhubung ke internet.",
                            "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            lblStatus.Text = "Uji bandwidth gagal"
        Finally
            pbUji.Value = 0
            SelesaiProses()
        End Try
    End Sub

    ' =================================================================
    '  EVENT: btnCekAP.Click -> Keamanan Access Point
    ' =================================================================
    Private Async Sub btnCekAP_Click(sender As Object, e As EventArgs) Handles btnCekAP.Click
        If sedangProses Then Return

        Dim ip = txtIpAp.Text.Trim()

        ' Validasi input (MessageBox PERINGATAN)
        If ip = "" Then
            MessageBox.Show("Alamat IP access point wajib diisi.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtIpAp.Focus()
            Return
        End If
        Dim dummy As Net.IPAddress = Nothing
        If Not Net.IPAddress.TryParse(ip, dummy) Then
            MessageBox.Show("Format alamat IP tidak valid. Contoh: 192.168.1.1", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtIpAp.Focus()
            Return
        End If

        ' Konfirmasi izin (MessageBox KONFIRMASI Yes/No)
        Dim izin = MessageBox.Show(
            $"Anda akan memindai perangkat pada {ip}.{vbCrLf}{vbCrLf}" &
            "Lakukan HANYA pada perangkat milik sendiri atau yang Anda diizinkan memeriksanya." &
            vbCrLf & vbCrLf & "Lanjutkan pemindaian?",
            "Konfirmasi Izin Pemindaian", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If izin <> DialogResult.Yes Then
            lblStatus.Text = "Pemindaian dibatalkan"
            Return
        End If

        MulaiProses($"Memeriksa access point {ip}...")
        lvHasilAP.Items.Clear()
        lblStatusAP.Text = "Status: memeriksa..."
        lblStatusAP.ForeColor = Drawing.SystemColors.ControlText
        lblSaran.Text = ""

        Try
            Dim r = Await apChecker.PeriksaAsync(ip, ctsAktif.Token)

            Dim it As New ListViewItem(r.Merek)
            it.SubItems.Add(r.Tipe)
            it.SubItems.Add(r.Uid)
            it.SubItems.Add(r.Password)
            it.SubItems.Add(If(r.Status = SecurityStatus.Rentan, "RENTAN", "AMAN"))
            lvHasilAP.Items.Add(it)

            If r.Status = SecurityStatus.Rentan Then
                lblStatusAP.Text = "Status: RENTAN"
                lblStatusAP.ForeColor = Drawing.Color.Firebrick
            Else
                lblStatusAP.Text = "Status: AMAN"
                lblStatusAP.ForeColor = Drawing.Color.ForestGreen
            End If
            lblSaran.Text = "Saran: " & r.Saran

            hasilApTerakhir =
                $"=== KEAMANAN ACCESS POINT ==={vbCrLf}" &
                $"Alamat  : {r.Alamat}{vbCrLf}" &
                $"Merek   : {r.Merek}{vbCrLf}" &
                $"Tipe    : {r.Tipe}{vbCrLf}" &
                $"UID     : {r.Uid}{vbCrLf}" &
                $"Password: {r.Password}{vbCrLf}" &
                $"Status  : {If(r.Status = SecurityStatus.Rentan, "RENTAN", "AMAN")}{vbCrLf}" &
                $"Saran   : {r.Saran}{vbCrLf}"

            lblStatus.Text = "Pemeriksaan AP selesai"
        Catch ex As OperationCanceledException
            lblStatus.Text = "Pemeriksaan dibatalkan"
        Catch ex As Exception
            MessageBox.Show("Pemeriksaan gagal: " & ex.Message, "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            lblStatusAP.Text = "Status: -"
            lblStatus.Text = "Pemeriksaan AP gagal"
        Finally
            SelesaiProses()
        End Try
    End Sub

    ' =================================================================
    '  EVENT: btnJalankan.Click -> Ping / Tracert
    ' =================================================================
    Private Async Sub btnJalankan_Click(sender As Object, e As EventArgs) Handles btnJalankan.Click
        If sedangProses Then Return

        Dim host = txtHost.Text.Trim()
        If host = "" Then
            MessageBox.Show("Host atau alamat IP wajib diisi.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHost.Focus()
            Return
        End If
        If host.Contains(" ") Then
            MessageBox.Show("Host tidak boleh mengandung spasi.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHost.Focus()
            Return
        End If

        Dim perintah = If(cmbPerintah.SelectedItem IsNot Nothing, cmbPerintah.SelectedItem.ToString(), "Ping")
        txtHasil.Clear()
        lvHop.Items.Clear()

        If perintah = "Ping" Then
            MulaiProses($"Ping ke {host}...")
            Try
                Dim s = Await diag.PingAsync(host, AppSettings.JumlahPaketPing, AppSettings.TimeoutMs, ctsAktif.Token)
                txtHasil.Text = s.Teks
                hasilPingTerakhir = "=== PING ===" & vbCrLf & s.Teks
                lblStatus.Text = $"Ping selesai - rata-rata {s.RataRataMs:F0} ms, loss {s.PacketLossPersen:F0}%"
            Catch ex As OperationCanceledException
                lblStatus.Text = "Ping dibatalkan"
            Catch ex As Exception
                MessageBox.Show("Ping gagal: " & ex.Message, "Peringatan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                lblStatus.Text = "Ping gagal"
            Finally
                SelesaiProses()
            End Try
        Else
            MulaiProses($"Tracert ke {host}...")
            Try
                Dim hops = Await diag.TracertAsync(host, AppSettings.TimeoutMs, ctsAktif.Token)
                Dim sb As New StringBuilder()
                sb.AppendLine($"Tracert ke {host} (maks 30 hop):")
                sb.AppendLine()
                For Each h In hops
                    Dim lat = If(h.LatencyMs >= 0, h.LatencyMs & " ms", "*")
                    sb.AppendLine($"  {h.Nomor,2}  {h.Alamat,-16}  {lat,-7}  {h.Keterangan}")

                    Dim it As New ListViewItem(h.Nomor.ToString())
                    it.SubItems.Add(h.Alamat)
                    it.SubItems.Add(lat)
                    it.SubItems.Add(h.Keterangan)
                    lvHop.Items.Add(it)
                Next
                txtHasil.Text = sb.ToString()
                hasilPingTerakhir = "=== TRACERT ===" & vbCrLf & sb.ToString()
                lblStatus.Text = $"Tracert selesai - {hops.Count} hop"
            Catch ex As OperationCanceledException
                lblStatus.Text = "Tracert dibatalkan"
            Catch ex As Exception
                MessageBox.Show("Tracert gagal: " & ex.Message, "Peringatan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                lblStatus.Text = "Tracert gagal"
            Finally
                SelesaiProses()
            End Try
        End If
    End Sub

    ' =================================================================
    '  EVENT: Menu
    ' =================================================================
    Private Sub mnuPengaturan_Click(sender As Object, e As EventArgs) Handles mnuPengaturan.Click
        ' Custom dialog dengan ShowDialog
        Using dlg As New dlgSettings()
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                lblStatus.Text = "Pengaturan diperbarui"
            End If
        End Using
    End Sub

    Private Sub mnuSimpan_Click(sender As Object, e As EventArgs) Handles mnuSimpan.Click
        Dim isi = GabungHasil()
        If isi.Trim() = "" Then
            MessageBox.Show("Belum ada hasil untuk disimpan. Jalankan salah satu fitur terlebih dahulu.",
                            "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "Berkas Teks (*.txt)|*.txt"
            sfd.FileName = "hasil-iJAP-" & DateTime.Now.ToString("yyyyMMdd-HHmmss") & ".txt"
            If sfd.ShowDialog(Me) = DialogResult.OK Then
                Try
                    File.WriteAllText(sfd.FileName, isi, Encoding.UTF8)
                    MessageBox.Show("Hasil berhasil disimpan ke:" & vbCrLf & sfd.FileName,
                                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    lblStatus.Text = "Hasil disimpan"
                Catch ex As Exception
                    MessageBox.Show("Gagal menyimpan: " & ex.Message, "Peringatan",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End If
        End Using
    End Sub

    Private Sub mnuKeluar_Click(sender As Object, e As EventArgs) Handles mnuKeluar.Click
        Me.Close()
    End Sub

    Private Sub mnuTentang_Click(sender As Object, e As EventArgs) Handles mnuTentang.Click
        Using dlg As New dlgAbout()
            dlg.ShowDialog(Me)
        End Using
    End Sub

    ' =================================================================
    '  Konfirmasi saat menutup aplikasi
    ' =================================================================
    Private Sub frmMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If ScreenshotMode Then Return   ' lewati konfirmasi saat membuat gambar
        If sedangProses Then
            ctsAktif?.Cancel()
        End If
        Dim r = MessageBox.Show("Keluar dari iJAP?", "Konfirmasi",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If r <> DialogResult.Yes Then
            e.Cancel = True
        End If
    End Sub

    ' =================================================================
    '  DUKUNGAN TANGKAPAN LAYAR (untuk gambar dokumentasi)
    ' =================================================================
    Friend Sub PilihTab(index As Integer)
        If index >= 0 AndAlso index < tabUtama.TabPages.Count Then
            tabUtama.SelectedIndex = index
        End If
    End Sub

    ''' <summary>Mengisi kontrol dengan data ilustrasi untuk tangkapan layar.</summary>
    Friend Sub IsiContohData()
        ' --- Tab 1: Uji Bandwidth ---
        rbDalamNegeri.Checked = True
        pbUji.Value = 100
        lblLatency.Text = "18 ms"
        lblDownload.Text = "72,45 Mbps"
        lblUpload.Text = "21,30 Mbps"
        lblKategori.Text = "Baik"
        lblKategori.ForeColor = Drawing.Color.ForestGreen

        ' --- Tab 2: Keamanan AP ---
        txtIpAp.Text = "192.168.1.1"
        lvHasilAP.Items.Clear()
        Dim it1 As New ListViewItem("TP-Link")
        it1.SubItems.Add("TL-WR841N")
        it1.SubItems.Add("admin")
        it1.SubItems.Add("admin")
        it1.SubItems.Add("RENTAN")
        lvHasilAP.Items.Add(it1)
        lblStatusAP.Text = "Status: RENTAN"
        lblStatusAP.ForeColor = Drawing.Color.Firebrick
        lblSaran.Text = "Saran: Segera ganti UID dan password bawaan pabrik dengan kata sandi yang kuat."

        ' --- Tab 3: Ping / Tracert ---
        cmbPerintah.SelectedIndex = 1   ' Tracert
        txtHost.Text = "8.8.8.8"
        Dim contoh =
            "Tracert ke 8.8.8.8 (maks 30 hop):" & vbCrLf & vbCrLf &
            "   1  192.168.1.1       1 ms     Gateway" & vbCrLf &
            "   2  192.168.1.2       2 ms     Access Point" & vbCrLf &
            "   3  10.20.0.1         8 ms     Jaringan lokal / router ISP" & vbCrLf &
            "   4  114.5.12.34       12 ms    IP Publik (ISP)" & vbCrLf &
            "   5  8.8.8.8           25 ms    Tujuan" & vbCrLf
        txtHasil.Text = contoh
        lvHop.Items.Clear()
        Dim hopData = {
            {"1", "192.168.1.1", "1 ms", "Gateway"},
            {"2", "192.168.1.2", "2 ms", "Access Point"},
            {"3", "10.20.0.1", "8 ms", "Jaringan lokal / router ISP"},
            {"4", "114.5.12.34", "12 ms", "IP Publik (ISP)"},
            {"5", "8.8.8.8", "25 ms", "Tujuan"}
        }
        For i As Integer = 0 To hopData.GetLength(0) - 1
            Dim it As New ListViewItem(hopData(i, 0))
            it.SubItems.Add(hopData(i, 1))
            it.SubItems.Add(hopData(i, 2))
            it.SubItems.Add(hopData(i, 3))
            lvHop.Items.Add(it)
        Next

        lblStatus.Text = "Contoh hasil (data ilustrasi)"
    End Sub

    ' =================================================================
    '  HELPER
    ' =================================================================
    Private Function HitungKategori(mbps As Double) As String
        ' Operator perbandingan + konstanta ambang batas
        If mbps >= BATAS_BAIK Then
            Return "Baik"
        ElseIf mbps >= BATAS_SEDANG Then
            Return "Sedang"
        Else
            Return "Buruk"
        End If
    End Function

    Private Function WarnaKategori(kategori As String) As Drawing.Color
        Select Case kategori
            Case "Baik" : Return Drawing.Color.ForestGreen
            Case "Sedang" : Return Drawing.Color.DarkOrange
            Case Else : Return Drawing.Color.Firebrick
        End Select
    End Function

    ''' <summary>Format kecepatan sesuai satuan pilihan pengguna.</summary>
    Private Function FormatKecepatan(mbps As Double) As String
        If AppSettings.Satuan = SatuanHasil.MByte Then
            ' 1 Byte = 8 bit -> MB/s = Mbps / 8
            Return (mbps / BITS_PER_BYTE).ToString("F2") & " MB/s"
        Else
            Return mbps.ToString("F2") & " Mbps"
        End If
    End Function

    Private Function NamaWilayah(r As ServerRegion) As String
        Select Case r
            Case ServerRegion.DalamNegeri : Return "Dalam Negeri"
            Case ServerRegion.Asia : Return "Asia"
            Case Else : Return "Global"
        End Select
    End Function

    Private Function GabungHasil() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("Laporan Hasil iJAP")
        sb.AppendLine("Dibuat: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))
        sb.AppendLine(New String("="c, 40))
        sb.AppendLine()
        If hasilBwTerakhir <> "" Then sb.AppendLine(hasilBwTerakhir) : sb.AppendLine()
        If hasilApTerakhir <> "" Then sb.AppendLine(hasilApTerakhir) : sb.AppendLine()
        If hasilPingTerakhir <> "" Then sb.AppendLine(hasilPingTerakhir) : sb.AppendLine()
        Return sb.ToString()
    End Function

    ''' <summary>Kunci UI saat proses berjalan + siapkan pembatalan.</summary>
    Private Sub MulaiProses(pesan As String)
        sedangProses = True
        ctsAktif = New CancellationTokenSource()
        btnMulaiUji.Enabled = False
        btnCekAP.Enabled = False
        btnJalankan.Enabled = False
        Cursor = Cursors.AppStarting
        lblStatus.Text = pesan
    End Sub

    Private Sub SelesaiProses()
        sedangProses = False
        ctsAktif?.Dispose()
        ctsAktif = Nothing
        btnMulaiUji.Enabled = True
        btnCekAP.Enabled = True
        btnJalankan.Enabled = True
        Cursor = Cursors.Default
    End Sub

End Class
