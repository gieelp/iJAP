' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : ContohPerhitungan.vb
'  Materi    : Variabel, Konstanta, dan Operator Aritmatika (Dok. 7/8)
'  Keterangan: Contoh perhitungan kualitas koneksi. Dipanggil sekali saat
'              aplikasi dijalankan (lihat frmMain_Load) sehingga hasilnya
'              tampil di jendela Output/Debug -> "hasil perhitungan saat
'              dijalankan" (Gambar 10).
' =====================================================================

Imports System

Public Module ContohPerhitungan

    ' Konstanta: ambang kualitas dan faktor konversi
    Private Const BATAS_BAIK As Double = 50
    Private Const BATAS_SEDANG As Double = 10
    Private Const BITS_PER_BYTE As Integer = 8

    ''' <summary>
    '''  Menghitung contoh kecepatan, rata-rata latency, dan packet loss
    '''  memakai variabel, konstanta, dan operator aritmatika.
    ''' </summary>
    Public Function Jalankan() As String
        ' Variabel: data pengukuran
        Dim ukuranMB As Double = 25
        Dim detik As Double = 4.2
        Dim kecepatanMbps As Double
        Dim latensi As Integer = 18

        ' Operator aritmatika
        kecepatanMbps = (ukuranMB * BITS_PER_BYTE) / detik   ' kecepatan = (ukuran x 8) / waktu
        Dim t1 As Integer = 16, t2 As Integer = 18, t3 As Integer = 20
        Dim rata2 As Double = (t1 + t2 + t3) / 3
        Dim kirim As Integer = 10, terima As Integer = 9
        Dim loss As Double = (kirim - terima) / kirim * 100

        ' Operator lain: Mod, \, ^
        Dim totalDetik As Integer = 125
        Dim menit As Integer = totalDetik \ 60        ' pembagian bulat
        Dim sisaDetik As Integer = totalDetik Mod 60  ' sisa detik (modulus)
        Dim kuadrat As Double = rata2 ^ 2             ' pangkat

        ' Penilaian kualitas dari konstanta ambang batas
        Dim kategori As String =
            If(kecepatanMbps >= BATAS_BAIK, "Baik",
               If(kecepatanMbps >= BATAS_SEDANG, "Sedang", "Buruk"))

        Return $"kecepatan={kecepatanMbps:F2} Mbps ({kategori}); " &
               $"rata2 latency={rata2:F1} ms; loss={loss:F0}%; " &
               $"waktu={menit} mnt {sisaDetik} dtk; latensi={latensi} ms; rata2^2={kuadrat:F0}"
    End Function

End Module
