' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : NetworkEngine.vb
'  Keterangan: Logika inti tiga fitur (dipisah dari UI):
'              1) Uji Bandwidth
'              2) Pemeriksaan keamanan Access Point
'              3) Diagnosis Ping / Tracert
' =====================================================================

Imports System
Imports System.Collections.Generic
Imports System.Net
Imports System.Net.Http
Imports System.Net.NetworkInformation
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks

' ---------------------------------------------------------------------
'  STRUKTUR HASIL
' ---------------------------------------------------------------------

''' <summary>Hasil satu kali uji bandwidth.</summary>
Public Class BandwidthResult
    Public Property Region As ServerRegion
    Public Property NamaServer As String
    Public Property LatencyMs As Integer
    Public Property DownloadMbps As Double
    Public Property UploadMbps As Double
    Public Property Keterangan As String = ""
End Class

''' <summary>Hasil pemeriksaan keamanan access point.</summary>
Public Class ApResult
    Public Property Alamat As String
    Public Property Merek As String = "Tidak dikenal"
    Public Property Tipe As String = "Tidak dikenal"
    Public Property Uid As String = "-"
    Public Property Password As String = "-"
    Public Property Status As SecurityStatus = SecurityStatus.Aman
    Public Property Saran As String = ""
End Class

''' <summary>Satu baris hop pada hasil Tracert.</summary>
Public Class HopResult
    Public Property Nomor As Integer
    Public Property Alamat As String
    Public Property LatencyMs As Integer   ' -1 = request timed out
    Public Property Role As HopRole
    Public Property Keterangan As String
End Class

''' <summary>Hasil ringkas perintah Ping.</summary>
Public Class PingSummary
    Public Property RataRataMs As Double
    Public Property PacketLossPersen As Double
    Public Property Teks As String
End Class


' ---------------------------------------------------------------------
'  1) UJI BANDWIDTH
' ---------------------------------------------------------------------
Public Class BandwidthTester

    ' Endpoint pengukuran (Cloudflare Speed) - mengembalikan/menerima
    ' sejumlah byte sehingga throughput dapat diukur secara nyata.
    Private Const DOWN_URL As String = "https://speed.cloudflare.com/__down?bytes={0}"
    Private Const UP_URL As String = "https://speed.cloudflare.com/__up"

    Private Const DOWN_BYTES As Integer = 10_000_000  ' 10 MB
    Private Const UP_BYTES As Integer = 4_000_000      ' 4 MB
    Private Const BITS_PER_BYTE As Integer = 8

    ''' <summary>Host untuk mengukur latency sesuai wilayah.</summary>
    Private Shared Function HostLatency(region As ServerRegion) As String
        Select Case region
            Case ServerRegion.DalamNegeri : Return "1.1.1.1"   ' PoP terdekat (Jakarta)
            Case ServerRegion.Asia : Return "8.8.8.8"          ' Google (Asia)
            Case Else : Return "9.9.9.9"                        ' Quad9 (Global)
        End Select
    End Function

    Private Shared Function NamaServer(region As ServerRegion) As String
        Select Case region
            Case ServerRegion.DalamNegeri : Return "Server Dalam Negeri"
            Case ServerRegion.Asia : Return "Server Asia"
            Case Else : Return "Server Global"
        End Select
    End Function

    ''' <summary>
    '''  Menjalankan uji bandwidth secara asinkron. 'progress' melaporkan
    '''  kemajuan 0-100 untuk mengisi ProgressBar.
    ''' </summary>
    Public Async Function RunAsync(region As ServerRegion,
                                   progress As IProgress(Of Integer),
                                   token As CancellationToken) As Task(Of BandwidthResult)

        Dim hasil As New BandwidthResult With {
            .Region = region,
            .NamaServer = NamaServer(region)
        }

        ' --- 1. Latency (ping 4x, ambil rata-rata) ---
        progress?.Report(5)
        hasil.LatencyMs = Await UkurLatency(HostLatency(region), token)

        ' --- 2. Download ---
        progress?.Report(15)
        hasil.DownloadMbps = Await UkurDownload(token, progress)

        ' --- 3. Upload ---
        progress?.Report(70)
        hasil.UploadMbps = Await UkurUpload(token)

        progress?.Report(100)
        Return hasil
    End Function

    Private Async Function UkurLatency(host As String, token As CancellationToken) As Task(Of Integer)
        Try
            Dim total As Long = 0, ok As Integer = 0
            Using p As New Ping()
                For i As Integer = 1 To 4
                    token.ThrowIfCancellationRequested()
                    Dim r = Await p.SendPingAsync(host, 1500)
                    If r.Status = IPStatus.Success Then
                        total += r.RoundtripTime
                        ok += 1
                    End If
                Next
            End Using
            If ok = 0 Then Return -1
            Return CInt(total / ok)
        Catch
            Return -1
        End Try
    End Function

    Private Async Function UkurDownload(token As CancellationToken, progress As IProgress(Of Integer)) As Task(Of Double)
        Dim url = String.Format(DOWN_URL, DOWN_BYTES)
        Using client As New HttpClient()
            client.Timeout = TimeSpan.FromSeconds(60)
            Dim sw = Diagnostics.Stopwatch.StartNew()
            Dim totalBytes As Long = 0
            Using resp = Await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token)
                resp.EnsureSuccessStatusCode()
                Using stream = Await resp.Content.ReadAsStreamAsync()
                    Dim buffer(81920 - 1) As Byte
                    Dim read As Integer
                    Do
                        read = Await stream.ReadAsync(buffer, 0, buffer.Length, token)
                        If read <= 0 Then Exit Do
                        totalBytes += read
                        ' 15% -> 70% selama download
                        Dim pct As Integer = 15 + CInt(55.0 * totalBytes / DOWN_BYTES)
                        progress?.Report(Math.Min(70, pct))
                    Loop
                End Using
            End Using
            sw.Stop()
            Dim detik = Math.Max(0.001, sw.Elapsed.TotalSeconds)
            ' kecepatan = (ukuran x 8) / waktu  ->  Mbps
            Return (totalBytes * BITS_PER_BYTE) / detik / 1_000_000.0
        End Using
    End Function

    Private Async Function UkurUpload(token As CancellationToken) As Task(Of Double)
        Try
            Dim payload(UP_BYTES - 1) As Byte  ' data uji
            Using client As New HttpClient()
                client.Timeout = TimeSpan.FromSeconds(60)
                Dim sw = Diagnostics.Stopwatch.StartNew()
                Using content As New ByteArrayContent(payload)
                    Dim resp = Await client.PostAsync(UP_URL, content, token)
                    resp.EnsureSuccessStatusCode()
                End Using
                sw.Stop()
                Dim detik = Math.Max(0.001, sw.Elapsed.TotalSeconds)
                Return (payload.Length * BITS_PER_BYTE) / detik / 1_000_000.0
            End Using
        Catch
            Return 0
        End Try
    End Function

End Class


' ---------------------------------------------------------------------
'  2) PEMERIKSAAN KEAMANAN ACCESS POINT
' ---------------------------------------------------------------------
Public Class ApSecurityChecker

    ''' <summary>Satu pasang kredensial bawaan pabrik.</summary>
    Public Structure Kredensial
        Public Uid As String
        Public Pass As String
        Public Sub New(u As String, p As String)
            Uid = u : Pass = p
        End Sub
    End Structure

    ' Daftar kredensial umum yang terbatas (etika: bukan brute force).
    Private Shared ReadOnly Umum As Kredensial() = {
        New Kredensial("admin", "admin"),
        New Kredensial("admin", "password"),
        New Kredensial("admin", ""),
        New Kredensial("admin", "1234"),
        New Kredensial("user", "user"),
        New Kredensial("root", "root")
    }

    ' Peta kata kunci -> (merek, kredensial khas bawaan pabrik).
    Private Shared ReadOnly Merek As (Kunci As String, Nama As String, Cred As Kredensial)() = {
        ("tp-link", "TP-Link", New Kredensial("admin", "admin")),
        ("tplink", "TP-Link", New Kredensial("admin", "admin")),
        ("d-link", "D-Link", New Kredensial("admin", "")),
        ("dlink", "D-Link", New Kredensial("admin", "")),
        ("mikrotik", "MikroTik", New Kredensial("admin", "")),
        ("routeros", "MikroTik", New Kredensial("admin", "")),
        ("huawei", "Huawei", New Kredensial("admin", "admin")),
        ("zte", "ZTE", New Kredensial("admin", "admin")),
        ("tenda", "Tenda", New Kredensial("admin", "admin")),
        ("netgear", "Netgear", New Kredensial("admin", "password")),
        ("linksys", "Linksys", New Kredensial("admin", "admin")),
        ("asus", "ASUS", New Kredensial("admin", "admin"))
    }

    ''' <summary>
    '''  Memeriksa satu access point: identifikasi merek/tipe lalu mencoba
    '''  daftar kredensial bawaan pabrik yang terbatas.
    ''' </summary>
    Public Async Function PeriksaAsync(ip As String, token As CancellationToken) As Task(Of ApResult)
        Dim hasil As New ApResult With {.Alamat = ip}

        ' --- Identifikasi perangkat lewat header / judul halaman login ---
        Dim info = Await IdentifikasiAsync(ip, token)

        Dim gabung = (info.ServerHeader & " " & info.Realm & " " & info.Judul).ToLowerInvariant()
        Dim credKhas As Kredensial? = Nothing

        For Each m In Merek
            If gabung.Contains(m.Kunci) Then
                hasil.Merek = m.Nama
                credKhas = m.Cred
                Exit For
            End If
        Next

        ' Tipe diambil dari judul halaman bila ada.
        If Not String.IsNullOrWhiteSpace(info.Judul) Then
            hasil.Tipe = info.Judul.Trim()
            If hasil.Tipe.Length > 40 Then hasil.Tipe = hasil.Tipe.Substring(0, 40) & "..."
        End If

        ' --- Susun daftar kredensial yang dicoba (khas merek lebih dulu) ---
        Dim daftar As New List(Of Kredensial)()
        If credKhas.HasValue Then daftar.Add(credKhas.Value)
        For Each k In Umum
            If Not daftar.Exists(Function(x) x.Uid = k.Uid AndAlso x.Pass = k.Pass) Then
                daftar.Add(k)
            End If
        Next

        ' --- Coba login (HTTP Basic) ---
        For Each k In daftar
            token.ThrowIfCancellationRequested()
            If Await CobaKredensialAsync(ip, k, token) Then
                hasil.Status = SecurityStatus.Rentan
                hasil.Uid = If(k.Uid = "", "(kosong)", k.Uid)
                hasil.Password = If(k.Pass = "", "(kosong)", k.Pass)
                hasil.Saran = "Segera ganti UID dan password bawaan pabrik dengan kata sandi yang kuat."
                Return hasil
            End If
        Next

        hasil.Status = SecurityStatus.Aman
        hasil.Saran = "Tidak ada kredensial bawaan pabrik yang berhasil. Tetap gunakan kata sandi yang kuat."
        Return hasil
    End Function

    ''' <summary>
    '''  Mengambil Server header, realm autentikasi, dan judul halaman
    '''  login untuk menebak merek/tipe perangkat.
    ''' </summary>
    Private Async Function IdentifikasiAsync(ip As String, token As CancellationToken) _
            As Task(Of (ServerHeader As String, Realm As String, Judul As String))

        Dim serverHeader As String = ""
        Dim realm As String = ""
        Dim judul As String = ""
        Try
            Using handler As New HttpClientHandler()
                handler.AllowAutoRedirect = True
                Using client As New HttpClient(handler)
                    client.Timeout = TimeSpan.FromSeconds(5)
                    Using resp = Await client.GetAsync($"http://{ip}/", token)
                        If resp.Headers.Server IsNot Nothing Then
                            serverHeader = resp.Headers.Server.ToString()
                        End If
                        If resp.Headers.WwwAuthenticate IsNot Nothing Then
                            realm = resp.Headers.WwwAuthenticate.ToString()
                        End If
                        Dim html = Await resp.Content.ReadAsStringAsync()
                        Dim lower = html.ToLowerInvariant()
                        Dim i = lower.IndexOf("<title>")
                        If i >= 0 Then
                            Dim j = lower.IndexOf("</title>", i)
                            If j > i Then judul = html.Substring(i + 7, j - i - 7)
                        End If
                        ' Sertakan sebagian body untuk penebakan merek.
                        serverHeader &= " " & html.Substring(0, Math.Min(500, html.Length))
                    End Using
                End Using
            End Using
        Catch
            ' Perangkat mungkin tidak melayani HTTP; identifikasi dilewati.
        End Try
        Return (serverHeader, realm, judul)
    End Function

    Private Async Function CobaKredensialAsync(ip As String, k As Kredensial, token As CancellationToken) As Task(Of Boolean)
        Try
            Using handler As New HttpClientHandler()
                handler.AllowAutoRedirect = False
                Using client As New HttpClient(handler)
                    client.Timeout = TimeSpan.FromSeconds(5)
                    Using req As New HttpRequestMessage(HttpMethod.Get, $"http://{ip}/")
                        Dim raw = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{k.Uid}:{k.Pass}"))
                        req.Headers.Authorization = New Headers.AuthenticationHeaderValue("Basic", raw)
                        Using resp = Await client.SendAsync(req, token)
                            ' 401/403 = ditolak; selain itu dianggap diterima.
                            Return resp.StatusCode <> HttpStatusCode.Unauthorized AndAlso
                                   resp.StatusCode <> HttpStatusCode.Forbidden
                        End Using
                    End Using
                End Using
            End Using
        Catch
            Return False
        End Try
    End Function

End Class


' ---------------------------------------------------------------------
'  3) DIAGNOSIS PING / TRACERT
' ---------------------------------------------------------------------
Public Class NetDiagnostics

    ''' <summary>Menjalankan Ping dan menghitung rata-rata latency & packet loss.</summary>
    Public Async Function PingAsync(host As String, jumlah As Integer, timeoutMs As Integer,
                                    token As CancellationToken) As Task(Of PingSummary)
        Dim sb As New StringBuilder()
        Dim totalMs As Long = 0
        Dim berhasil As Integer = 0
        sb.AppendLine($"Ping ke {host} dengan {jumlah} paket:")
        sb.AppendLine()

        Using p As New Ping()
            For i As Integer = 1 To jumlah
                token.ThrowIfCancellationRequested()
                Try
                    Dim r = Await p.SendPingAsync(host, timeoutMs)
                    If r.Status = IPStatus.Success Then
                        berhasil += 1
                        totalMs += r.RoundtripTime
                        sb.AppendLine($"  Balasan dari {r.Address}: waktu={r.RoundtripTime} ms TTL={r.Options?.Ttl}")
                    Else
                        sb.AppendLine($"  Gagal: {r.Status}")
                    End If
                Catch ex As Exception
                    sb.AppendLine($"  Error: {ex.Message}")
                End Try
            Next
        End Using

        Dim loss = (jumlah - berhasil) / CDbl(jumlah) * 100.0
        Dim rata = If(berhasil > 0, totalMs / CDbl(berhasil), 0.0)
        sb.AppendLine()
        sb.AppendLine($"Statistik: terkirim={jumlah}, diterima={berhasil}, hilang={jumlah - berhasil} ({loss:F0}% loss)")
        If berhasil > 0 Then sb.AppendLine($"Rata-rata latency = {rata:F0} ms")

        Return New PingSummary With {.RataRataMs = rata, .PacketLossPersen = loss, .Teks = sb.ToString()}
    End Function

    ''' <summary>
    '''  Traceroute manual memakai Ping dengan TTL bertingkat, lalu memberi
    '''  keterangan peran tiap IP (Gateway, Access Point, Jaringan Lokal,
    '''  IP Publik, Tujuan).
    ''' </summary>
    Public Async Function TracertAsync(host As String, timeoutMs As Integer,
                                       token As CancellationToken) As Task(Of List(Of HopResult))
        Const MAX_HOP As Integer = 30
        Dim tujuanIp As IPAddress = Nothing
        Try
            Dim addrs = Await Dns.GetHostAddressesAsync(host)
            For Each a In addrs
                If a.AddressFamily = Sockets.AddressFamily.InterNetwork Then
                    tujuanIp = a : Exit For
                End If
            Next
            If tujuanIp Is Nothing AndAlso addrs.Length > 0 Then tujuanIp = addrs(0)
        Catch
            Throw New Exception($"Host '{host}' tidak dapat diselesaikan (DNS).")
        End Try

        Dim hops As New List(Of HopResult)()
        Dim buffer() As Byte = Encoding.ASCII.GetBytes("iJAP-tracert-probe")

        Using p As New Ping()
            For ttl As Integer = 1 To MAX_HOP
                token.ThrowIfCancellationRequested()
                Dim opts As New PingOptions(ttl, True)
                Dim alamat As String = "*"
                Dim rtt As Integer = -1
                Try
                    Dim r = Await p.SendPingAsync(tujuanIp, timeoutMs, buffer, opts)
                    If r.Address IsNot Nothing AndAlso Not r.Address.Equals(IPAddress.Any) Then
                        alamat = r.Address.ToString()
                    End If
                    If r.Status = IPStatus.Success OrElse r.Status = IPStatus.TtlExpired Then
                        rtt = CInt(r.RoundtripTime)
                    End If

                    hops.Add(New HopResult With {.Nomor = ttl, .Alamat = alamat, .LatencyMs = rtt})

                    If r.Status = IPStatus.Success Then Exit For   ' sampai tujuan
                Catch ex As Exception
                    hops.Add(New HopResult With {.Nomor = ttl, .Alamat = "*", .LatencyMs = -1})
                End Try
            Next
        End Using

        BeriPeranIP(hops)
        Return hops
    End Function

    ''' <summary>Menetapkan HopRole dan keterangan tiap hop.</summary>
    Private Sub BeriPeranIP(hops As List(Of HopResult))
        Dim terakhir = hops.Count - 1
        For idx As Integer = 0 To terakhir
            Dim h = hops(idx)
            Dim privat = IsPrivate(h.Alamat)

            If idx = terakhir Then
                h.Role = HopRole.Tujuan
            ElseIf h.Alamat = "*" Then
                h.Role = HopRole.JaringanLokal
            ElseIf h.Nomor = 1 AndAlso privat Then
                h.Role = HopRole.Gateway
            ElseIf h.Nomor = 2 AndAlso privat Then
                h.Role = HopRole.AccessPoint
            ElseIf privat Then
                h.Role = HopRole.JaringanLokal
            Else
                h.Role = HopRole.IPPublik
            End If

            h.Keterangan = KeteranganRole(h.Role)
        Next
    End Sub

    Public Shared Function KeteranganRole(role As HopRole) As String
        Select Case role
            Case HopRole.Gateway : Return "Gateway"
            Case HopRole.AccessPoint : Return "Access Point"
            Case HopRole.JaringanLokal : Return "Jaringan lokal / router ISP"
            Case HopRole.IPPublik : Return "IP Publik (ISP)"
            Case HopRole.Tujuan : Return "Tujuan"
            Case Else : Return ""
        End Select
    End Function

    ''' <summary>Cek apakah alamat termasuk rentang IP privat (RFC 1918).</summary>
    Public Shared Function IsPrivate(ip As String) As Boolean
        Dim addr As IPAddress = Nothing
        If Not IPAddress.TryParse(ip, addr) Then Return False
        Dim b = addr.GetAddressBytes()
        If b.Length <> 4 Then Return False
        If b(0) = 10 Then Return True
        If b(0) = 192 AndAlso b(1) = 168 Then Return True
        If b(0) = 172 AndAlso b(1) >= 16 AndAlso b(1) <= 31 Then Return True
        If b(0) = 127 Then Return True
        Return False
    End Function

End Class
