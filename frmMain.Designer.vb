' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : frmMain.Designer.vb
'  Keterangan: Tata letak jendela utama: MenuStrip, TabControl (3 tab),
'              GroupBox, Panel, common controls, dan StatusStrip.
' =====================================================================

Imports System.Windows.Forms
Imports System.Drawing

Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    ' ---- Menu ----
    Friend WithEvents menuStrip As MenuStrip
    Friend WithEvents mnuFile As ToolStripMenuItem
    Friend WithEvents mnuSimpan As ToolStripMenuItem
    Friend WithEvents sepFile As ToolStripSeparator
    Friend WithEvents mnuKeluar As ToolStripMenuItem
    Friend WithEvents mnuTools As ToolStripMenuItem
    Friend WithEvents mnuPengaturan As ToolStripMenuItem
    Friend WithEvents mnuHelp As ToolStripMenuItem
    Friend WithEvents mnuTentang As ToolStripMenuItem

    ' ---- Tab utama ----
    Friend WithEvents tabUtama As TabControl
    Friend WithEvents tabBandwidth As TabPage
    Friend WithEvents tabKeamanan As TabPage
    Friend WithEvents tabPing As TabPage

    ' ---- Tab 1: Uji Bandwidth ----
    Friend WithEvents grpServer As GroupBox
    Friend WithEvents rbDalamNegeri As RadioButton
    Friend WithEvents rbAsia As RadioButton
    Friend WithEvents rbGlobal As RadioButton
    Friend WithEvents btnMulaiUji As Button
    Friend WithEvents pbUji As ProgressBar
    Friend WithEvents grpHasilBw As GroupBox
    Friend WithEvents lblLatencyCap As Label
    Friend WithEvents lblLatency As Label
    Friend WithEvents lblDownloadCap As Label
    Friend WithEvents lblDownload As Label
    Friend WithEvents lblUploadCap As Label
    Friend WithEvents lblUpload As Label
    Friend WithEvents lblKategoriCap As Label
    Friend WithEvents lblKategori As Label

    ' ---- Tab 2: Keamanan AP ----
    Friend WithEvents lblIpCap As Label
    Friend WithEvents txtIpAp As TextBox
    Friend WithEvents btnCekAP As Button
    Friend WithEvents lblStatusAP As Label
    Friend WithEvents lvHasilAP As ListView
    Friend WithEvents colMerek As ColumnHeader
    Friend WithEvents colTipe As ColumnHeader
    Friend WithEvents colUid As ColumnHeader
    Friend WithEvents colPass As ColumnHeader
    Friend WithEvents colStatus As ColumnHeader
    Friend WithEvents lblSaran As Label

    ' ---- Tab 3: Ping / Tracert ----
    Friend WithEvents lblPerintahCap As Label
    Friend WithEvents cmbPerintah As ComboBox
    Friend WithEvents lblHostCap As Label
    Friend WithEvents txtHost As TextBox
    Friend WithEvents chkResolve As CheckBox
    Friend WithEvents btnJalankan As Button
    Friend WithEvents txtHasil As TextBox
    Friend WithEvents lvHop As ListView
    Friend WithEvents colHop As ColumnHeader
    Friend WithEvents colAlamat As ColumnHeader
    Friend WithEvents colLatency As ColumnHeader
    Friend WithEvents colKet As ColumnHeader

    ' ---- Status bar ----
    Friend WithEvents statusStrip As StatusStrip
    Friend WithEvents lblStatus As ToolStripStatusLabel

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.menuStrip = New MenuStrip()
        Me.mnuFile = New ToolStripMenuItem()
        Me.mnuSimpan = New ToolStripMenuItem()
        Me.sepFile = New ToolStripSeparator()
        Me.mnuKeluar = New ToolStripMenuItem()
        Me.mnuTools = New ToolStripMenuItem()
        Me.mnuPengaturan = New ToolStripMenuItem()
        Me.mnuHelp = New ToolStripMenuItem()
        Me.mnuTentang = New ToolStripMenuItem()
        Me.tabUtama = New TabControl()
        Me.tabBandwidth = New TabPage()
        Me.tabKeamanan = New TabPage()
        Me.tabPing = New TabPage()
        Me.grpServer = New GroupBox()
        Me.rbDalamNegeri = New RadioButton()
        Me.rbAsia = New RadioButton()
        Me.rbGlobal = New RadioButton()
        Me.btnMulaiUji = New Button()
        Me.pbUji = New ProgressBar()
        Me.grpHasilBw = New GroupBox()
        Me.lblLatencyCap = New Label()
        Me.lblLatency = New Label()
        Me.lblDownloadCap = New Label()
        Me.lblDownload = New Label()
        Me.lblUploadCap = New Label()
        Me.lblUpload = New Label()
        Me.lblKategoriCap = New Label()
        Me.lblKategori = New Label()
        Me.lblIpCap = New Label()
        Me.txtIpAp = New TextBox()
        Me.btnCekAP = New Button()
        Me.lblStatusAP = New Label()
        Me.lvHasilAP = New ListView()
        Me.colMerek = New ColumnHeader()
        Me.colTipe = New ColumnHeader()
        Me.colUid = New ColumnHeader()
        Me.colPass = New ColumnHeader()
        Me.colStatus = New ColumnHeader()
        Me.lblSaran = New Label()
        Me.lblPerintahCap = New Label()
        Me.cmbPerintah = New ComboBox()
        Me.lblHostCap = New Label()
        Me.txtHost = New TextBox()
        Me.chkResolve = New CheckBox()
        Me.btnJalankan = New Button()
        Me.txtHasil = New TextBox()
        Me.lvHop = New ListView()
        Me.colHop = New ColumnHeader()
        Me.colAlamat = New ColumnHeader()
        Me.colLatency = New ColumnHeader()
        Me.colKet = New ColumnHeader()
        Me.statusStrip = New StatusStrip()
        Me.lblStatus = New ToolStripStatusLabel()
        Me.menuStrip.SuspendLayout()
        Me.tabUtama.SuspendLayout()
        Me.tabBandwidth.SuspendLayout()
        Me.tabKeamanan.SuspendLayout()
        Me.tabPing.SuspendLayout()
        Me.grpServer.SuspendLayout()
        Me.grpHasilBw.SuspendLayout()
        Me.statusStrip.SuspendLayout()
        Me.SuspendLayout()
        '
        ' menuStrip
        '
        Me.menuStrip.Items.AddRange(New ToolStripItem() {Me.mnuFile, Me.mnuTools, Me.mnuHelp})
        Me.menuStrip.Location = New Point(0, 0)
        Me.menuStrip.Name = "menuStrip"
        Me.menuStrip.Size = New Size(824, 24)
        Me.menuStrip.TabIndex = 0
        '
        ' mnuFile
        '
        Me.mnuFile.DropDownItems.AddRange(New ToolStripItem() {Me.mnuSimpan, Me.sepFile, Me.mnuKeluar})
        Me.mnuFile.Name = "mnuFile"
        Me.mnuFile.Size = New Size(37, 20)
        Me.mnuFile.Text = "File"
        '
        ' mnuSimpan
        '
        Me.mnuSimpan.Name = "mnuSimpan"
        Me.mnuSimpan.ShortcutKeys = CType(Keys.Control Or Keys.S, Keys)
        Me.mnuSimpan.Size = New Size(180, 22)
        Me.mnuSimpan.Text = "Simpan Hasil..."
        '
        ' mnuKeluar
        '
        Me.mnuKeluar.Name = "mnuKeluar"
        Me.mnuKeluar.Size = New Size(180, 22)
        Me.mnuKeluar.Text = "Keluar"
        '
        ' sepFile
        '
        Me.sepFile.Name = "sepFile"
        Me.sepFile.Size = New Size(177, 6)
        '
        ' mnuTools
        '
        Me.mnuTools.DropDownItems.AddRange(New ToolStripItem() {Me.mnuPengaturan})
        Me.mnuTools.Name = "mnuTools"
        Me.mnuTools.Size = New Size(46, 20)
        Me.mnuTools.Text = "Tools"
        '
        ' mnuPengaturan
        '
        Me.mnuPengaturan.Name = "mnuPengaturan"
        Me.mnuPengaturan.Size = New Size(180, 22)
        Me.mnuPengaturan.Text = "Pengaturan..."
        '
        ' mnuHelp
        '
        Me.mnuHelp.DropDownItems.AddRange(New ToolStripItem() {Me.mnuTentang})
        Me.mnuHelp.Name = "mnuHelp"
        Me.mnuHelp.Size = New Size(44, 20)
        Me.mnuHelp.Text = "Help"
        '
        ' mnuTentang
        '
        Me.mnuTentang.Name = "mnuTentang"
        Me.mnuTentang.Size = New Size(180, 22)
        Me.mnuTentang.Text = "Tentang iJAP..."
        '
        ' tabUtama
        '
        Me.tabUtama.Controls.Add(Me.tabBandwidth)
        Me.tabUtama.Controls.Add(Me.tabKeamanan)
        Me.tabUtama.Controls.Add(Me.tabPing)
        Me.tabUtama.Dock = DockStyle.Fill
        Me.tabUtama.Location = New Point(0, 24)
        Me.tabUtama.Name = "tabUtama"
        Me.tabUtama.Padding = New Point(12, 6)
        Me.tabUtama.SelectedIndex = 0
        Me.tabUtama.Size = New Size(824, 535)
        Me.tabUtama.TabIndex = 1
        '
        ' tabBandwidth
        '
        Me.tabBandwidth.Controls.Add(Me.grpServer)
        Me.tabBandwidth.Controls.Add(Me.btnMulaiUji)
        Me.tabBandwidth.Controls.Add(Me.pbUji)
        Me.tabBandwidth.Controls.Add(Me.grpHasilBw)
        Me.tabBandwidth.Location = New Point(4, 28)
        Me.tabBandwidth.Name = "tabBandwidth"
        Me.tabBandwidth.Padding = New Padding(3)
        Me.tabBandwidth.Size = New Size(816, 503)
        Me.tabBandwidth.TabIndex = 0
        Me.tabBandwidth.Text = "Uji Bandwidth"
        Me.tabBandwidth.UseVisualStyleBackColor = True
        '
        ' grpServer
        '
        Me.grpServer.Controls.Add(Me.rbDalamNegeri)
        Me.grpServer.Controls.Add(Me.rbAsia)
        Me.grpServer.Controls.Add(Me.rbGlobal)
        Me.grpServer.Location = New Point(18, 18)
        Me.grpServer.Name = "grpServer"
        Me.grpServer.Size = New Size(260, 140)
        Me.grpServer.TabIndex = 0
        Me.grpServer.TabStop = False
        Me.grpServer.Text = "Target Server"
        '
        ' rbDalamNegeri
        '
        Me.rbDalamNegeri.AutoSize = True
        Me.rbDalamNegeri.Checked = True
        Me.rbDalamNegeri.Location = New Point(18, 32)
        Me.rbDalamNegeri.Name = "rbDalamNegeri"
        Me.rbDalamNegeri.Size = New Size(97, 19)
        Me.rbDalamNegeri.TabIndex = 0
        Me.rbDalamNegeri.TabStop = True
        Me.rbDalamNegeri.Text = "Dalam Negeri"
        '
        ' rbAsia
        '
        Me.rbAsia.AutoSize = True
        Me.rbAsia.Location = New Point(18, 64)
        Me.rbAsia.Name = "rbAsia"
        Me.rbAsia.Size = New Size(47, 19)
        Me.rbAsia.TabIndex = 1
        Me.rbAsia.Text = "Asia"
        '
        ' rbGlobal
        '
        Me.rbGlobal.AutoSize = True
        Me.rbGlobal.Location = New Point(18, 96)
        Me.rbGlobal.Name = "rbGlobal"
        Me.rbGlobal.Size = New Size(60, 19)
        Me.rbGlobal.TabIndex = 2
        Me.rbGlobal.Text = "Global"
        '
        ' btnMulaiUji
        '
        Me.btnMulaiUji.Location = New Point(300, 32)
        Me.btnMulaiUji.Name = "btnMulaiUji"
        Me.btnMulaiUji.Size = New Size(150, 40)
        Me.btnMulaiUji.TabIndex = 1
        Me.btnMulaiUji.Text = "Mulai Uji"
        Me.btnMulaiUji.UseVisualStyleBackColor = True
        '
        ' pbUji
        '
        Me.pbUji.Location = New Point(300, 96)
        Me.pbUji.Name = "pbUji"
        Me.pbUji.Size = New Size(480, 24)
        Me.pbUji.TabIndex = 2
        '
        ' grpHasilBw
        '
        Me.grpHasilBw.Controls.Add(Me.lblLatencyCap)
        Me.grpHasilBw.Controls.Add(Me.lblLatency)
        Me.grpHasilBw.Controls.Add(Me.lblDownloadCap)
        Me.grpHasilBw.Controls.Add(Me.lblDownload)
        Me.grpHasilBw.Controls.Add(Me.lblUploadCap)
        Me.grpHasilBw.Controls.Add(Me.lblUpload)
        Me.grpHasilBw.Controls.Add(Me.lblKategoriCap)
        Me.grpHasilBw.Controls.Add(Me.lblKategori)
        Me.grpHasilBw.Location = New Point(18, 180)
        Me.grpHasilBw.Name = "grpHasilBw"
        Me.grpHasilBw.Size = New Size(762, 200)
        Me.grpHasilBw.TabIndex = 3
        Me.grpHasilBw.TabStop = False
        Me.grpHasilBw.Text = "Hasil"
        '
        ' lblLatencyCap
        '
        Me.lblLatencyCap.AutoSize = True
        Me.lblLatencyCap.Location = New Point(24, 40)
        Me.lblLatencyCap.Name = "lblLatencyCap"
        Me.lblLatencyCap.Size = New Size(53, 15)
        Me.lblLatencyCap.Text = "Latency:"
        '
        ' lblLatency
        '
        Me.lblLatency.AutoSize = True
        Me.lblLatency.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.lblLatency.Location = New Point(180, 38)
        Me.lblLatency.Name = "lblLatency"
        Me.lblLatency.Size = New Size(18, 19)
        Me.lblLatency.Text = "-"
        '
        ' lblDownloadCap
        '
        Me.lblDownloadCap.AutoSize = True
        Me.lblDownloadCap.Location = New Point(24, 80)
        Me.lblDownloadCap.Name = "lblDownloadCap"
        Me.lblDownloadCap.Size = New Size(66, 15)
        Me.lblDownloadCap.Text = "Download:"
        '
        ' lblDownload
        '
        Me.lblDownload.AutoSize = True
        Me.lblDownload.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.lblDownload.Location = New Point(180, 78)
        Me.lblDownload.Name = "lblDownload"
        Me.lblDownload.Size = New Size(18, 19)
        Me.lblDownload.Text = "-"
        '
        ' lblUploadCap
        '
        Me.lblUploadCap.AutoSize = True
        Me.lblUploadCap.Location = New Point(24, 120)
        Me.lblUploadCap.Name = "lblUploadCap"
        Me.lblUploadCap.Size = New Size(51, 15)
        Me.lblUploadCap.Text = "Upload:"
        '
        ' lblUpload
        '
        Me.lblUpload.AutoSize = True
        Me.lblUpload.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.lblUpload.Location = New Point(180, 118)
        Me.lblUpload.Name = "lblUpload"
        Me.lblUpload.Size = New Size(18, 19)
        Me.lblUpload.Text = "-"
        '
        ' lblKategoriCap
        '
        Me.lblKategoriCap.AutoSize = True
        Me.lblKategoriCap.Location = New Point(24, 160)
        Me.lblKategoriCap.Name = "lblKategoriCap"
        Me.lblKategoriCap.Size = New Size(55, 15)
        Me.lblKategoriCap.Text = "Kualitas:"
        '
        ' lblKategori
        '
        Me.lblKategori.AutoSize = True
        Me.lblKategori.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
        Me.lblKategori.Location = New Point(178, 156)
        Me.lblKategori.Name = "lblKategori"
        Me.lblKategori.Size = New Size(20, 21)
        Me.lblKategori.Text = "-"
        '
        ' tabKeamanan
        '
        Me.tabKeamanan.Controls.Add(Me.lblIpCap)
        Me.tabKeamanan.Controls.Add(Me.txtIpAp)
        Me.tabKeamanan.Controls.Add(Me.btnCekAP)
        Me.tabKeamanan.Controls.Add(Me.lblStatusAP)
        Me.tabKeamanan.Controls.Add(Me.lvHasilAP)
        Me.tabKeamanan.Controls.Add(Me.lblSaran)
        Me.tabKeamanan.Location = New Point(4, 28)
        Me.tabKeamanan.Name = "tabKeamanan"
        Me.tabKeamanan.Padding = New Padding(3)
        Me.tabKeamanan.Size = New Size(816, 503)
        Me.tabKeamanan.TabIndex = 1
        Me.tabKeamanan.Text = "Keamanan AP"
        Me.tabKeamanan.UseVisualStyleBackColor = True
        '
        ' lblIpCap
        '
        Me.lblIpCap.AutoSize = True
        Me.lblIpCap.Location = New Point(18, 24)
        Me.lblIpCap.Name = "lblIpCap"
        Me.lblIpCap.Size = New Size(96, 15)
        Me.lblIpCap.Text = "IP Access Point:"
        '
        ' txtIpAp
        '
        Me.txtIpAp.Location = New Point(130, 21)
        Me.txtIpAp.Name = "txtIpAp"
        Me.txtIpAp.PlaceholderText = "mis. 192.168.1.1"
        Me.txtIpAp.Size = New Size(220, 23)
        Me.txtIpAp.TabIndex = 0
        '
        ' btnCekAP
        '
        Me.btnCekAP.Location = New Point(370, 19)
        Me.btnCekAP.Name = "btnCekAP"
        Me.btnCekAP.Size = New Size(150, 28)
        Me.btnCekAP.TabIndex = 1
        Me.btnCekAP.Text = "Cek Keamanan"
        Me.btnCekAP.UseVisualStyleBackColor = True
        '
        ' lblStatusAP
        '
        Me.lblStatusAP.AutoSize = True
        Me.lblStatusAP.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
        Me.lblStatusAP.Location = New Point(18, 62)
        Me.lblStatusAP.Name = "lblStatusAP"
        Me.lblStatusAP.Size = New Size(58, 20)
        Me.lblStatusAP.Text = "Status: -"
        '
        ' lvHasilAP
        '
        Me.lvHasilAP.Columns.AddRange(New ColumnHeader() {Me.colMerek, Me.colTipe, Me.colUid, Me.colPass, Me.colStatus})
        Me.lvHasilAP.FullRowSelect = True
        Me.lvHasilAP.GridLines = True
        Me.lvHasilAP.Location = New Point(18, 96)
        Me.lvHasilAP.Name = "lvHasilAP"
        Me.lvHasilAP.Size = New Size(762, 260)
        Me.lvHasilAP.TabIndex = 2
        Me.lvHasilAP.UseCompatibleStateImageBehavior = False
        Me.lvHasilAP.View = View.Details
        '
        ' colMerek
        '
        Me.colMerek.Text = "Merek"
        Me.colMerek.Width = 150
        '
        ' colTipe
        '
        Me.colTipe.Text = "Tipe"
        Me.colTipe.Width = 200
        '
        ' colUid
        '
        Me.colUid.Text = "UID Teridentifikasi"
        Me.colUid.Width = 150
        '
        ' colPass
        '
        Me.colPass.Text = "Password Teridentifikasi"
        Me.colPass.Width = 160
        '
        ' colStatus
        '
        Me.colStatus.Text = "Status"
        Me.colStatus.Width = 90
        '
        ' lblSaran
        '
        Me.lblSaran.Location = New Point(18, 370)
        Me.lblSaran.Name = "lblSaran"
        Me.lblSaran.Size = New Size(762, 60)
        Me.lblSaran.TabIndex = 3
        Me.lblSaran.Text = ""
        '
        ' tabPing
        '
        Me.tabPing.Controls.Add(Me.lblPerintahCap)
        Me.tabPing.Controls.Add(Me.cmbPerintah)
        Me.tabPing.Controls.Add(Me.lblHostCap)
        Me.tabPing.Controls.Add(Me.txtHost)
        Me.tabPing.Controls.Add(Me.chkResolve)
        Me.tabPing.Controls.Add(Me.btnJalankan)
        Me.tabPing.Controls.Add(Me.txtHasil)
        Me.tabPing.Controls.Add(Me.lvHop)
        Me.tabPing.Location = New Point(4, 28)
        Me.tabPing.Name = "tabPing"
        Me.tabPing.Padding = New Padding(3)
        Me.tabPing.Size = New Size(816, 503)
        Me.tabPing.TabIndex = 2
        Me.tabPing.Text = "Ping / Tracert"
        Me.tabPing.UseVisualStyleBackColor = True
        '
        ' lblPerintahCap
        '
        Me.lblPerintahCap.AutoSize = True
        Me.lblPerintahCap.Location = New Point(18, 24)
        Me.lblPerintahCap.Name = "lblPerintahCap"
        Me.lblPerintahCap.Size = New Size(58, 15)
        Me.lblPerintahCap.Text = "Perintah:"
        '
        ' cmbPerintah
        '
        Me.cmbPerintah.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cmbPerintah.Location = New Point(82, 21)
        Me.cmbPerintah.Name = "cmbPerintah"
        Me.cmbPerintah.Size = New Size(120, 23)
        Me.cmbPerintah.TabIndex = 0
        '
        ' lblHostCap
        '
        Me.lblHostCap.AutoSize = True
        Me.lblHostCap.Location = New Point(220, 24)
        Me.lblHostCap.Name = "lblHostCap"
        Me.lblHostCap.Size = New Size(56, 15)
        Me.lblHostCap.Text = "Host / IP:"
        '
        ' txtHost
        '
        Me.txtHost.Location = New Point(282, 21)
        Me.txtHost.Name = "txtHost"
        Me.txtHost.PlaceholderText = "mis. 8.8.8.8 atau google.com"
        Me.txtHost.Size = New Size(260, 23)
        Me.txtHost.TabIndex = 1
        '
        ' chkResolve
        '
        Me.chkResolve.AutoSize = True
        Me.chkResolve.Checked = True
        Me.chkResolve.CheckState = CheckState.Checked
        Me.chkResolve.Location = New Point(560, 23)
        Me.chkResolve.Name = "chkResolve"
        Me.chkResolve.Size = New Size(175, 19)
        Me.chkResolve.TabIndex = 2
        Me.chkResolve.Text = "Selesaikan nama host (DNS)"
        Me.chkResolve.UseVisualStyleBackColor = True
        '
        ' btnJalankan
        '
        Me.btnJalankan.Location = New Point(18, 54)
        Me.btnJalankan.Name = "btnJalankan"
        Me.btnJalankan.Size = New Size(150, 30)
        Me.btnJalankan.TabIndex = 3
        Me.btnJalankan.Text = "Jalankan"
        Me.btnJalankan.UseVisualStyleBackColor = True
        '
        ' txtHasil
        '
        Me.txtHasil.Font = New Font("Consolas", 9.0!)
        Me.txtHasil.Location = New Point(18, 96)
        Me.txtHasil.Multiline = True
        Me.txtHasil.Name = "txtHasil"
        Me.txtHasil.ReadOnly = True
        Me.txtHasil.ScrollBars = ScrollBars.Both
        Me.txtHasil.Size = New Size(390, 388)
        Me.txtHasil.TabIndex = 4
        Me.txtHasil.WordWrap = False
        '
        ' lvHop
        '
        Me.lvHop.Columns.AddRange(New ColumnHeader() {Me.colHop, Me.colAlamat, Me.colLatency, Me.colKet})
        Me.lvHop.FullRowSelect = True
        Me.lvHop.GridLines = True
        Me.lvHop.Location = New Point(420, 96)
        Me.lvHop.Name = "lvHop"
        Me.lvHop.Size = New Size(360, 388)
        Me.lvHop.TabIndex = 5
        Me.lvHop.UseCompatibleStateImageBehavior = False
        Me.lvHop.View = View.Details
        '
        ' colHop
        '
        Me.colHop.Text = "Hop"
        Me.colHop.Width = 45
        '
        ' colAlamat
        '
        Me.colAlamat.Text = "Alamat IP"
        Me.colAlamat.Width = 120
        '
        ' colLatency
        '
        Me.colLatency.Text = "Latency"
        Me.colLatency.Width = 70
        '
        ' colKet
        '
        Me.colKet.Text = "Keterangan"
        Me.colKet.Width = 120
        '
        ' statusStrip
        '
        Me.statusStrip.Items.AddRange(New ToolStripItem() {Me.lblStatus})
        Me.statusStrip.Location = New Point(0, 559)
        Me.statusStrip.Name = "statusStrip"
        Me.statusStrip.Size = New Size(824, 22)
        Me.statusStrip.TabIndex = 2
        '
        ' lblStatus
        '
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New Size(28, 17)
        Me.lblStatus.Text = "Siap"
        '
        ' frmMain
        '
        Me.AutoScaleDimensions = New SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(824, 581)
        Me.Controls.Add(Me.tabUtama)
        Me.Controls.Add(Me.statusStrip)
        Me.Controls.Add(Me.menuStrip)
        Me.MainMenuStrip = Me.menuStrip
        Me.MinimumSize = New Size(700, 520)
        Me.Name = "frmMain"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "iJAP - intelligence Jaringan Aman Pintar"
        Me.menuStrip.ResumeLayout(False)
        Me.menuStrip.PerformLayout()
        Me.tabUtama.ResumeLayout(False)
        Me.tabBandwidth.ResumeLayout(False)
        Me.tabBandwidth.PerformLayout()
        Me.tabKeamanan.ResumeLayout(False)
        Me.tabKeamanan.PerformLayout()
        Me.tabPing.ResumeLayout(False)
        Me.tabPing.PerformLayout()
        Me.grpServer.ResumeLayout(False)
        Me.grpServer.PerformLayout()
        Me.grpHasilBw.ResumeLayout(False)
        Me.grpHasilBw.PerformLayout()
        Me.statusStrip.ResumeLayout(False)
        Me.statusStrip.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

End Class
