' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : dlgSettings.Designer.vb
'  Keterangan: Tata letak custom dialog pengaturan (Panel container,
'              NumericUpDown, ComboBox, Button).
' =====================================================================

Imports System.Windows.Forms
Imports System.Drawing

Partial Class dlgSettings
    Inherits System.Windows.Forms.Form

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

    Friend WithEvents pnlIsi As Panel
    Friend WithEvents lblPaketCap As Label
    Friend WithEvents nudPaket As NumericUpDown
    Friend WithEvents lblTimeoutCap As Label
    Friend WithEvents nudTimeout As NumericUpDown
    Friend WithEvents lblSatuanCap As Label
    Friend WithEvents cmbSatuan As ComboBox
    Friend WithEvents btnOK As Button
    Friend WithEvents btnBatal As Button

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlIsi = New Panel()
        Me.lblPaketCap = New Label()
        Me.nudPaket = New NumericUpDown()
        Me.lblTimeoutCap = New Label()
        Me.nudTimeout = New NumericUpDown()
        Me.lblSatuanCap = New Label()
        Me.cmbSatuan = New ComboBox()
        Me.btnOK = New Button()
        Me.btnBatal = New Button()
        Me.pnlIsi.SuspendLayout()
        CType(Me.nudPaket, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudTimeout, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' pnlIsi
        '
        Me.pnlIsi.BorderStyle = BorderStyle.FixedSingle
        Me.pnlIsi.Controls.Add(Me.lblPaketCap)
        Me.pnlIsi.Controls.Add(Me.nudPaket)
        Me.pnlIsi.Controls.Add(Me.lblTimeoutCap)
        Me.pnlIsi.Controls.Add(Me.nudTimeout)
        Me.pnlIsi.Controls.Add(Me.lblSatuanCap)
        Me.pnlIsi.Controls.Add(Me.cmbSatuan)
        Me.pnlIsi.Location = New Point(16, 16)
        Me.pnlIsi.Name = "pnlIsi"
        Me.pnlIsi.Size = New Size(388, 150)
        Me.pnlIsi.TabIndex = 0
        '
        ' lblPaketCap
        '
        Me.lblPaketCap.AutoSize = True
        Me.lblPaketCap.Location = New Point(18, 22)
        Me.lblPaketCap.Name = "lblPaketCap"
        Me.lblPaketCap.Size = New Size(108, 15)
        Me.lblPaketCap.Text = "Jumlah paket ping:"
        '
        ' nudPaket
        '
        Me.nudPaket.Location = New Point(240, 20)
        Me.nudPaket.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.nudPaket.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudPaket.Name = "nudPaket"
        Me.nudPaket.Size = New Size(120, 23)
        Me.nudPaket.TabIndex = 0
        Me.nudPaket.Value = New Decimal(New Integer() {4, 0, 0, 0})
        '
        ' lblTimeoutCap
        '
        Me.lblTimeoutCap.AutoSize = True
        Me.lblTimeoutCap.Location = New Point(18, 62)
        Me.lblTimeoutCap.Name = "lblTimeoutCap"
        Me.lblTimeoutCap.Size = New Size(80, 15)
        Me.lblTimeoutCap.Text = "Timeout (ms):"
        '
        ' nudTimeout
        '
        Me.nudTimeout.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        Me.nudTimeout.Location = New Point(240, 60)
        Me.nudTimeout.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        Me.nudTimeout.Minimum = New Decimal(New Integer() {100, 0, 0, 0})
        Me.nudTimeout.Name = "nudTimeout"
        Me.nudTimeout.Size = New Size(120, 23)
        Me.nudTimeout.TabIndex = 1
        Me.nudTimeout.Value = New Decimal(New Integer() {1000, 0, 0, 0})
        '
        ' lblSatuanCap
        '
        Me.lblSatuanCap.AutoSize = True
        Me.lblSatuanCap.Location = New Point(18, 104)
        Me.lblSatuanCap.Name = "lblSatuanCap"
        Me.lblSatuanCap.Size = New Size(78, 15)
        Me.lblSatuanCap.Text = "Satuan hasil:"
        '
        ' cmbSatuan
        '
        Me.cmbSatuan.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cmbSatuan.Location = New Point(180, 101)
        Me.cmbSatuan.Name = "cmbSatuan"
        Me.cmbSatuan.Size = New Size(180, 23)
        Me.cmbSatuan.TabIndex = 2
        '
        ' btnOK
        '
        Me.btnOK.DialogResult = DialogResult.OK
        Me.btnOK.Location = New Point(228, 180)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New Size(80, 30)
        Me.btnOK.TabIndex = 1
        Me.btnOK.Text = "OK"
        Me.btnOK.UseVisualStyleBackColor = True
        '
        ' btnBatal
        '
        Me.btnBatal.DialogResult = DialogResult.Cancel
        Me.btnBatal.Location = New Point(320, 180)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New Size(84, 30)
        Me.btnBatal.TabIndex = 2
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.UseVisualStyleBackColor = True
        '
        ' dlgSettings
        '
        Me.AcceptButton = Me.btnOK
        Me.AutoScaleDimensions = New SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.CancelButton = Me.btnBatal
        Me.ClientSize = New Size(420, 226)
        Me.Controls.Add(Me.pnlIsi)
        Me.Controls.Add(Me.btnOK)
        Me.Controls.Add(Me.btnBatal)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "dlgSettings"
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "Pengaturan iJAP"
        Me.pnlIsi.ResumeLayout(False)
        Me.pnlIsi.PerformLayout()
        CType(Me.nudPaket, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudTimeout, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

End Class
