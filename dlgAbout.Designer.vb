' =====================================================================
'  iJAP - intelligence Jaringan Aman Pintar
'  File      : dlgAbout.Designer.vb
'  Keterangan: Dialog "Tentang aplikasi" yang dibuka dari menu Help.
' =====================================================================

Imports System.Windows.Forms
Imports System.Drawing

Partial Class dlgAbout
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

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSub As Label
    Friend WithEvents lblInfo As Label
    Friend WithEvents btnTutup As Button

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblJudul = New Label()
        Me.lblSub = New Label()
        Me.lblInfo = New Label()
        Me.btnTutup = New Button()
        Me.SuspendLayout()
        '
        ' lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New Font("Segoe UI", 22.0!, FontStyle.Bold)
        Me.lblJudul.ForeColor = Color.FromArgb(13, 71, 161)
        Me.lblJudul.Location = New Point(24, 20)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New Size(84, 40)
        Me.lblJudul.Text = "iJAP"
        '
        ' lblSub
        '
        Me.lblSub.AutoSize = True
        Me.lblSub.Font = New Font("Segoe UI", 10.0!)
        Me.lblSub.Location = New Point(28, 64)
        Me.lblSub.Name = "lblSub"
        Me.lblSub.Size = New Size(210, 19)
        Me.lblSub.Text = "intelligence Jaringan Aman Pintar"
        '
        ' lblInfo
        '
        Me.lblInfo.Location = New Point(28, 100)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New Size(400, 150)
        Me.lblInfo.Text = ""
        '
        ' btnTutup
        '
        Me.btnTutup.DialogResult = DialogResult.OK
        Me.btnTutup.Location = New Point(336, 258)
        Me.btnTutup.Name = "btnTutup"
        Me.btnTutup.Size = New Size(90, 30)
        Me.btnTutup.TabIndex = 0
        Me.btnTutup.Text = "Tutup"
        Me.btnTutup.UseVisualStyleBackColor = True
        '
        ' dlgAbout
        '
        Me.AcceptButton = Me.btnTutup
        Me.AutoScaleDimensions = New SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.CancelButton = Me.btnTutup
        Me.ClientSize = New Size(448, 304)
        Me.Controls.Add(Me.lblJudul)
        Me.Controls.Add(Me.lblSub)
        Me.Controls.Add(Me.lblInfo)
        Me.Controls.Add(Me.btnTutup)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "dlgAbout"
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "Tentang iJAP"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

End Class
