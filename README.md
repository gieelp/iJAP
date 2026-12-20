# iJAP — intelligence Jaringan Aman Pintar

Aplikasi desktop (Windows Forms, VB.NET, .NET 8) untuk **network engineer**:

1. **Uji Bandwidth** — mengukur latency, download, dan upload ke server Dalam Negeri / Asia / Global, lalu memberi kategori kualitas (Baik / Sedang / Buruk).
2. **Keamanan Access Point** — memeriksa apakah sebuah access point masih memakai UID/password bawaan pabrik (hanya untuk perangkat milik sendiri / yang diizinkan).
3. **Ping / Tracert** — diagnosis konektivitas; Tracert menampilkan peran tiap IP per hop (Gateway, Access Point, Jaringan Lokal, IP Publik, Tujuan).

Dibuat untuk Ujian Tengah Semester mata kuliah **Pemrograman Visual (IF 104)** —
Gilang Gita Purchila · NIM 250401010558 · Informatika, Universitas Siber Asia.

## Materi Pemrograman Visual yang diterapkan

| Materi | Lokasi dalam kode |
|---|---|
| Form | `frmMain`, `dlgSettings`, `dlgAbout` |
| Container controls | `TabControl`, `GroupBox` (`grpServer`), `Panel` (`pnlIsi`) |
| Common controls | `Label`, `TextBox`, `Button`, `RadioButton`, `ComboBox`, `CheckBox`, `ProgressBar`, `NumericUpDown` |
| Button & Menu events | `btnMulaiUji.Click`, `rb*.CheckedChanged`, `btnCekAP.Click`, `btnJalankan.Click`, `mnu*.Click` |
| Message Box | Konfirmasi (YesNo/Question), Peringatan (OK/Warning), Informasi (OK/Information) |
| Custom Dialog | `dlgSettings` dipanggil dengan `ShowDialog()` |
| Variabel, Konstanta, Operator | `frmMain.vb` & `NetworkEngine.vb` (`BATAS_BAIK`, `BITS_PER_BYTE`, rumus kecepatan) |
| Tipe Enumerasi | `ServerRegion`, `SecurityStatus`, `HopRole` di `Enums.vb` |

## Struktur berkas

```
iJAP/
├── iJAP.vbproj            Proyek .NET 8 Windows Forms (VB.NET)
├── app.manifest           Manifest aplikasi (DPI, asInvoker)
├── Program.vb             Entry point (Sub Main)
├── Enums.vb               ServerRegion, SecurityStatus, HopRole
├── AppSettings.vb         Pengaturan bersama (jumlah paket, timeout, satuan)
├── NetworkEngine.vb       Logika 3 fitur (BandwidthTester, ApSecurityChecker, NetDiagnostics)
├── frmMain.vb             Jendela utama (logika & event handler)
├── frmMain.Designer.vb    Tata letak jendela utama
├── dlgSettings.vb         Custom dialog pengaturan (logika)
├── dlgSettings.Designer.vb
├── dlgAbout.vb            Dialog "Tentang" (logika)
└── dlgAbout.Designer.vb
```

## Menjalankan

Prasyarat: **.NET 8 SDK** di Windows 10/11.

```powershell
dotnet build        # kompilasi
dotnet run          # jalankan aplikasi
```

## Catatan etika & akurasi

- Pemeriksaan keamanan hanya untuk perangkat milik sendiri atau yang diizinkan; memakai
  daftar kredensial bawaan pabrik yang **terbatas**, bukan brute force. Aplikasi meminta
  konfirmasi izin sebelum memindai.
- Hasil uji bandwidth bersifat **perkiraan** karena bergantung pada kondisi jaringan
  dan server uji.
