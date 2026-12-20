# Panduan: unggah ke GitHub & jalankan build otomatis (GitHub Actions)

Dengan ini, aplikasi iJAP akan **di-build otomatis di server GitHub (Windows)**.
GitHub tidak terkena kebijakan WDAC laptop Anda, sehingga:
- `.exe` berhasil dibuat dan **bisa Anda unduh** untuk dijalankan di PC yang sesuai;
- ada **log build** sebagai bukti proses (cocok untuk Gambar 12–17);
- workflow juga **mencoba membuat screenshot UI (PNG) otomatis**.

## Langkah

1. Buat akun di <https://github.com> (gratis) lalu buat repository baru,
   misal `iJAP` (boleh Private). **Jangan** centang "Add README".

2. Di laptop, buka **Command Prompt** di folder proyek:
   ```cmd
   cd c:\Users\GGP\Documents\APPGGP\iJAP
   git remote add origin https://github.com/<username>/iJAP.git
   git push -u origin main
   ```
   (Saat diminta login, gunakan akun GitHub Anda / Personal Access Token.)

3. Buka repository di browser → tab **Actions**. Workflow **"Build iJAP"**
   berjalan otomatis. Tunggu sampai tanda centang hijau.

4. Klik run yang selesai → bagian **Artifacts** di bawah:
   - **`iJAP-exe`** — unduh `iJAP.exe` (self-contained, tinggal jalankan di PC/VM
     tanpa kebijakan WDAC).
   - **`iJAP-screenshots`** — PNG tampilan 3 tab + dialog (jika berhasil dibuat
     runner). Bila folder ini kosong, buat screenshot dengan `--shots` di PC yang
     bisa menjalankan aplikasi (lihat `PANDUAN-SCREENSHOT.md`).

## Untuk Gambar 12–17 (bukti proses)

- **Gambar 14 (terminal build)** & **Gambar 15 (versi tools)**: buka log step
  *"Tampilkan versi tools"* dan *"Build (Release)"* di tab Actions, lalu screenshot.
- **Gambar 17 (riwayat pengerjaan)**: tab **Commits** / grafik di GitHub, atau
  `git log --oneline --graph` di lokal.

> File `.github/workflows/build.yml` sudah termasuk dalam repo ini, jadi Actions
> langsung aktif begitu Anda push.
