<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDettDipendenti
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
        Me.DataGridViewIPE = New System.Windows.Forms.DataGridView()
        Me.DataGridViewPDO = New System.Windows.Forms.DataGridView()
        Me.DataGridViewSUP = New System.Windows.Forms.DataGridView()
        Me.DataGridViewUOR = New System.Windows.Forms.DataGridView()
        Me.DataGridViewDID = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblDettagli = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.DataGridProfilazioni = New System.Windows.Forms.DataGridView()
        CType(Me.DataGridViewIPE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridViewPDO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridViewSUP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridViewUOR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridViewDID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridProfilazioni, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridViewIPE
        '
        Me.DataGridViewIPE.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridViewIPE.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridViewIPE.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewIPE.Location = New System.Drawing.Point(55, 36)
        Me.DataGridViewIPE.Name = "DataGridViewIPE"
        Me.DataGridViewIPE.ReadOnly = True
        Me.DataGridViewIPE.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DataGridViewIPE.Size = New System.Drawing.Size(815, 84)
        Me.DataGridViewIPE.TabIndex = 0
        '
        'DataGridViewPDO
        '
        Me.DataGridViewPDO.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridViewPDO.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridViewPDO.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewPDO.Location = New System.Drawing.Point(55, 139)
        Me.DataGridViewPDO.Name = "DataGridViewPDO"
        Me.DataGridViewPDO.ReadOnly = True
        Me.DataGridViewPDO.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DataGridViewPDO.Size = New System.Drawing.Size(815, 92)
        Me.DataGridViewPDO.TabIndex = 1
        '
        'DataGridViewSUP
        '
        Me.DataGridViewSUP.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridViewSUP.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridViewSUP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewSUP.Location = New System.Drawing.Point(55, 250)
        Me.DataGridViewSUP.Name = "DataGridViewSUP"
        Me.DataGridViewSUP.ReadOnly = True
        Me.DataGridViewSUP.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DataGridViewSUP.Size = New System.Drawing.Size(815, 110)
        Me.DataGridViewSUP.TabIndex = 2
        '
        'DataGridViewUOR
        '
        Me.DataGridViewUOR.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridViewUOR.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridViewUOR.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewUOR.Location = New System.Drawing.Point(55, 387)
        Me.DataGridViewUOR.Name = "DataGridViewUOR"
        Me.DataGridViewUOR.ReadOnly = True
        Me.DataGridViewUOR.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DataGridViewUOR.Size = New System.Drawing.Size(815, 73)
        Me.DataGridViewUOR.TabIndex = 3
        '
        'DataGridViewDID
        '
        Me.DataGridViewDID.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridViewDID.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridViewDID.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewDID.Location = New System.Drawing.Point(55, 479)
        Me.DataGridViewDID.Name = "DataGridViewDID"
        Me.DataGridViewDID.ReadOnly = True
        Me.DataGridViewDID.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DataGridViewDID.Size = New System.Drawing.Size(815, 88)
        Me.DataGridViewDID.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(-4, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(99, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "IspezionePersonale"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(-1, 123)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(90, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "PersonnelDomain"
        '
        'Label3
        '
        Me.Label3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(-4, 234)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(92, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "SystemUserProfile"
        '
        'Label4
        '
        Me.Label4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(-4, 371)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 13)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "UserOrganization"
        '
        'Label5
        '
        Me.Label5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(-4, 463)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(89, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "DipendenteDetail"
        '
        'lblDettagli
        '
        Me.lblDettagli.AutoSize = True
        Me.lblDettagli.BackColor = System.Drawing.SystemColors.Control
        Me.lblDettagli.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDettagli.Location = New System.Drawing.Point(409, 9)
        Me.lblDettagli.Name = "lblDettagli"
        Me.lblDettagli.Size = New System.Drawing.Size(79, 20)
        Me.lblDettagli.TabIndex = 10
        Me.lblDettagli.Text = "lblDettagli"
        Me.lblDettagli.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label6
        '
        Me.Label6.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(-4, 570)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(151, 13)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Profilazioni da flusso personale"
        '
        'DataGridProfilazioni
        '
        Me.DataGridProfilazioni.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridProfilazioni.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridProfilazioni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridProfilazioni.Location = New System.Drawing.Point(55, 590)
        Me.DataGridProfilazioni.Name = "DataGridProfilazioni"
        Me.DataGridProfilazioni.ReadOnly = True
        Me.DataGridProfilazioni.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DataGridProfilazioni.Size = New System.Drawing.Size(815, 88)
        Me.DataGridProfilazioni.TabIndex = 11
        '
        'frmDettDipendenti
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(882, 690)
        Me.Controls.Add(Me.DataGridViewIPE)
        Me.Controls.Add(Me.DataGridProfilazioni)
        Me.Controls.Add(Me.DataGridViewDID)
        Me.Controls.Add(Me.DataGridViewUOR)
        Me.Controls.Add(Me.DataGridViewSUP)
        Me.Controls.Add(Me.DataGridViewPDO)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.lblDettagli)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(888, 718)
        Me.Name = "frmDettDipendenti"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Dettagli Dipendente"
        CType(Me.DataGridViewIPE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridViewPDO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridViewSUP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridViewUOR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridViewDID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridProfilazioni, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGridViewIPE As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewPDO As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewSUP As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewUOR As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewDID As System.Windows.Forms.DataGridView
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lblDettagli As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents DataGridProfilazioni As System.Windows.Forms.DataGridView
End Class
