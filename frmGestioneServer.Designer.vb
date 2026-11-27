<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmGestioneServer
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
        Me.btnServizi = New System.Windows.Forms.Button()
        Me.btnServer = New System.Windows.Forms.Button()
        Me.btnAmbienti = New System.Windows.Forms.Button()
        Me.btnCaratteristiche = New System.Windows.Forms.Button()
        Me.btn_JServiziAmbienti = New System.Windows.Forms.Button()
        Me.btn_JServerCaratteristiche = New System.Windows.Forms.Button()
        Me.btn_ambser_srv = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnServizi
        '
        Me.btnServizi.Location = New System.Drawing.Point(12, 113)
        Me.btnServizi.Name = "btnServizi"
        Me.btnServizi.Size = New System.Drawing.Size(75, 45)
        Me.btnServizi.TabIndex = 0
        Me.btnServizi.Text = "Servizi"
        Me.btnServizi.UseVisualStyleBackColor = True
        '
        'btnServer
        '
        Me.btnServer.Location = New System.Drawing.Point(360, 53)
        Me.btnServer.Name = "btnServer"
        Me.btnServer.Size = New System.Drawing.Size(75, 45)
        Me.btnServer.TabIndex = 1
        Me.btnServer.Text = "Server"
        Me.btnServer.UseVisualStyleBackColor = True
        '
        'btnAmbienti
        '
        Me.btnAmbienti.Location = New System.Drawing.Point(121, 113)
        Me.btnAmbienti.Name = "btnAmbienti"
        Me.btnAmbienti.Size = New System.Drawing.Size(75, 45)
        Me.btnAmbienti.TabIndex = 2
        Me.btnAmbienti.Text = "Ambienti"
        Me.btnAmbienti.UseVisualStyleBackColor = True
        '
        'btnCaratteristiche
        '
        Me.btnCaratteristiche.Location = New System.Drawing.Point(477, 113)
        Me.btnCaratteristiche.Name = "btnCaratteristiche"
        Me.btnCaratteristiche.Size = New System.Drawing.Size(83, 45)
        Me.btnCaratteristiche.TabIndex = 3
        Me.btnCaratteristiche.Text = "Caratteristiche"
        Me.btnCaratteristiche.UseVisualStyleBackColor = True
        '
        'btn_JServiziAmbienti
        '
        Me.btn_JServiziAmbienti.Location = New System.Drawing.Point(121, 53)
        Me.btn_JServiziAmbienti.Name = "btn_JServiziAmbienti"
        Me.btn_JServiziAmbienti.Size = New System.Drawing.Size(115, 45)
        Me.btn_JServiziAmbienti.TabIndex = 4
        Me.btn_JServiziAmbienti.Text = "Ambienti Per Servizi"
        Me.btn_JServiziAmbienti.UseVisualStyleBackColor = True
        '
        'btn_JServerCaratteristiche
        '
        Me.btn_JServerCaratteristiche.Location = New System.Drawing.Point(477, 62)
        Me.btn_JServerCaratteristiche.Name = "btn_JServerCaratteristiche"
        Me.btn_JServerCaratteristiche.Size = New System.Drawing.Size(136, 45)
        Me.btn_JServerCaratteristiche.TabIndex = 5
        Me.btn_JServerCaratteristiche.Text = "Caratteristiche per Server"
        Me.btn_JServerCaratteristiche.UseVisualStyleBackColor = True
        '
        'btn_ambser_srv
        '
        Me.btn_ambser_srv.Location = New System.Drawing.Point(210, 12)
        Me.btn_ambser_srv.Name = "btn_ambser_srv"
        Me.btn_ambser_srv.Size = New System.Drawing.Size(166, 35)
        Me.btn_ambser_srv.TabIndex = 6
        Me.btn_ambser_srv.Text = "Server per ambiente servizio"
        Me.btn_ambser_srv.UseVisualStyleBackColor = True
        '
        'frmGestioneServer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(650, 171)
        Me.Controls.Add(Me.btn_ambser_srv)
        Me.Controls.Add(Me.btn_JServerCaratteristiche)
        Me.Controls.Add(Me.btn_JServiziAmbienti)
        Me.Controls.Add(Me.btnCaratteristiche)
        Me.Controls.Add(Me.btnAmbienti)
        Me.Controls.Add(Me.btnServer)
        Me.Controls.Add(Me.btnServizi)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmGestioneServer"
        Me.Text = "GestioneServer"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnServizi As System.Windows.Forms.Button
    Friend WithEvents btnServer As System.Windows.Forms.Button
    Friend WithEvents btnAmbienti As System.Windows.Forms.Button
    Friend WithEvents btnCaratteristiche As System.Windows.Forms.Button
    Friend WithEvents btn_JServiziAmbienti As System.Windows.Forms.Button
    Friend WithEvents btn_JServerCaratteristiche As System.Windows.Forms.Button
    Friend WithEvents btn_ambser_srv As System.Windows.Forms.Button
End Class
