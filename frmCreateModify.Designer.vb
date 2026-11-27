<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCreateModify
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.AggiornaIP = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnSalva
        '
        Me.btnSalva.Location = New System.Drawing.Point(13, 430)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(130, 23)
        Me.btnSalva.TabIndex = 0
        Me.btnSalva.Text = "Conferma ed Esci"
        Me.btnSalva.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Location = New System.Drawing.Point(13, 13)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(604, 411)
        Me.Panel1.TabIndex = 1
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(460, 429)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(157, 23)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Annulla"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'AggiornaIP
        '
        Me.AggiornaIP.Location = New System.Drawing.Point(149, 429)
        Me.AggiornaIP.Name = "AggiornaIP"
        Me.AggiornaIP.Size = New System.Drawing.Size(130, 23)
        Me.AggiornaIP.TabIndex = 3
        Me.AggiornaIP.Text = "Aggiorna IP"
        Me.AggiornaIP.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.AggiornaIP.UseVisualStyleBackColor = True
        '
        'frmCreateModify
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(629, 465)
        Me.ControlBox = False
        Me.Controls.Add(Me.AggiornaIP)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnSalva)
        Me.Name = "frmCreateModify"
        Me.Text = "Crea Modifica Cancella"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnSalva As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents AggiornaIP As System.Windows.Forms.Button
End Class
