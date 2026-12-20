# Panduan membuat gambar dokumentasi iJAP

Aplikasi sudah **berhasil di-build** (0 error, 0 warning) dengan .NET 8 SDK.
Dokumen ini berisi cara menghasilkan gambar untuk melengkapi slide/makalah.

> Catatan: screenshot aplikasi tidak dapat dibuat otomatis dari lingkungan agen
> karena ada kebijakan **Application Control (WDAC)** yang memblokir eksekusi
> berkas hasil build di sesi tersebut. Jalankan perintah di bawah pada sesi
> Windows Anda sendiri (PowerShell biasa / Visual Studio), di mana aplikasi
> dapat berjalan normal.

---

## A. Gambar UI aplikasi — SUDAH DISEDIAKAN (docs/img)

Lima gambar ilustrasi UI iJAP sudah dibuat dalam format **SVG** (tajam, skalabel,
bisa langsung di-*Insert* ke PowerPoint 2016+/Word):

| Berkas SVG | Untuk |
|---|---|
| `app-tab1-bandwidth.svg` | Gambar 18 — Tab Uji Bandwidth |
| `app-tab2-keamanan.svg`  | Gambar 19 — Tab Keamanan AP (RENTAN) |
| `app-tab3-ping.svg`      | Gambar 20 — Tab Ping/Tracert |
| `dlg-settings.svg`       | Gambar 9 — Custom dialog Pengaturan |
| `dlg-about.svg`          | Gambar 2 — Dialog Tentang |
| `msgbox-konfirmasi.svg`  | Gambar 6 — MessageBox Konfirmasi (YesNo · Question) |
| `msgbox-peringatan.svg`  | Gambar 7 — MessageBox Peringatan (OK · Warning) |
| `msgbox-informasi.svg`   | Gambar 8 — MessageBox Informasi (OK · Information) |
| `terminal-build.svg`     | Gambar 14 — Terminal .NET (`dotnet build` sukses, 0 error) |

**Ingin format PNG?** Buka **`docs/img/konversi-png.html`** dengan klik dua kali
(berjalan di browser, tanpa internet), lalu klik **"Unduh semua PNG"**. Kelima
gambar PNG resolusi tinggi (2×) langsung tersimpan ke folder Unduhan.

> Alternatif tanpa konverter: di PowerPoint, *Insert ▸ Pictures* → pilih berkas
> `.svg`, klik kanan gambar ▸ *Save as Picture* → simpan sebagai `.png`.

### Opsional: tangkapan layar ASLI dari aplikasi berjalan

iJAP juga punya **mode tangkapan layar** bawaan yang mengisi data ilustrasi lalu
menyimpan gambar UI asli aplikasi ke folder `docs/img`.

```powershell
cd c:\Users\GGP\Documents\APPGGP\iJAP
dotnet run -- --shots docs\img
```

Akan menghasilkan:

| Berkas | Isi |
|---|---|
| `app-tab1-bandwidth.png` | Tab Uji Bandwidth (download/upload/latency + kategori) |
| `app-tab2-keamanan.png`  | Tab Keamanan AP (status RENTAN + tabel hasil) |
| `app-tab3-ping.png`      | Tab Ping/Tracert (kotak hasil + tabel hop) |
| `dlg-settings.png`       | Custom dialog Pengaturan |
| `dlg-about.png`          | Dialog Tentang |

Untuk tangkapan layar **lengkap dengan bingkai jendela** (title bar), jalankan
aplikasi biasa lalu tekan **Alt + PrtScn** pada tiap tab:

```powershell
dotnet run
```

---

## B. Gambar bukti proses pengerjaan (Gambar 12–17)

Gambar berikut adalah bukti kerja Anda sendiri — tangkap langsung di layar Anda:

1. **Tampilan VS Code** (Gambar 12) — buka folder proyek di VS Code, tampak
   Explorer + tab berkas kode, lalu PrtScn.
2. **Struktur folder** (Gambar 13) — lihat `docs/struktur-folder.txt`, atau
   screenshot panel Explorer VS Code.
3. **Terminal .NET** (Gambar 14) — screenshot hasil:
   ```powershell
   dotnet build
   dotnet run
   ```
4. **Versi tools** (Gambar 15):
   ```powershell
   dotnet --version
   code --version
   ```
   dan menu *Help ▸ About* di VS Code.
5. **Identitas & waktu** (Gambar 16) — screenshot layar yang memperlihatkan nama
   pengguna, tanggal, dan jam (mis. taskbar + jendela akun).
6. **Riwayat pengerjaan** (Gambar 17):
   ```powershell
   git init
   git add .
   git commit -m "iJAP: aplikasi UTS Pemrograman Visual"
   git log --oneline --graph
   ```

---

## Ringkas verifikasi build

```
dotnet build  ->  Build succeeded. 0 Warning(s) 0 Error(s)
```
