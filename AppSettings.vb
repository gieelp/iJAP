' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : AppSettings.vb
'  Keterangan: Pengaturan aplikasi yang dibagikan antar form, diisi
'              melalui custom dialog dlgSettings.
' =====================================================================

''' <summary>Satuan tampilan hasil uji bandwidth.</summary>
Public Enum SatuanHasil
    Mbit = 0   ' Megabit per detik (Mbps)
    MByte = 1  ' Megabyte per detik (MB/s)
End Enum

''' <summary>
'''  Menyimpan konfigurasi aplikasi yang dapat diubah pengguna lewat
'''  menu Tools -> Pengaturan (dlgSettings).
''' </summary>
Public Module AppSettings

    ' Jumlah paket untuk perintah Ping.
    Public Property JumlahPaketPing As Integer = 4

    ' Timeout per paket Ping (milidetik).
    Public Property TimeoutMs As Integer = 1000

    ' Satuan tampilan hasil uji bandwidth.
    Public Property Satuan As SatuanHasil = SatuanHasil.Mbit

End Module
