' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : Enums.vb
'  Materi    : Tipe Enumerasi (Dokumentasi 8 dari 8)
'  Keterangan: Nilai pilihan yang terdefinisi untuk wilayah server,
'              status keamanan, dan peran IP pada Tracert.
' =====================================================================

''' <summary>Wilayah server tujuan uji bandwidth.</summary>
Public Enum ServerRegion
    DalamNegeri = 1
    Asia = 2
    [Global] = 3
End Enum

''' <summary>Hasil pemeriksaan keamanan access point.</summary>
Public Enum SecurityStatus
    Aman
    Rentan
End Enum

''' <summary>Peran sebuah IP pada hasil Tracert.</summary>
Public Enum HopRole
    Gateway
    AccessPoint
    JaringanLokal
    IPPublik
    Tujuan
End Enum
