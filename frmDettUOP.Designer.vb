<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDettUOP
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
        Me.DataGridViewUOD = New System.Windows.Forms.DataGridView()
        Me.lblDettagli = New System.Windows.Forms.Label()
        CType(Me.DataGridViewUOD, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridViewUOD
        '
        Me.DataGridViewUOD.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridViewUOD.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridViewUOD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewUOD.Location = New System.Drawing.Point(16, 53)
        Me.DataGridViewUOD.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.DataGridViewUOD.Name = "DataGridViewUOD"
        Me.DataGridViewUOD.ReadOnly = True
        Me.DataGridViewUOD.RowHeadersWidth = 51
        Me.DataGridViewUOD.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DataGridViewUOD.Size = New System.Drawing.Size(1165, 246)
        Me.DataGridViewUOD.TabIndex = 1
        '
        'lblDettagli
        '
        Me.lblDettagli.AutoSize = True
        Me.lblDettagli.BackColor = System.Drawing.SystemColors.Control
        Me.lblDettagli.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDettagli.Location = New System.Drawing.Point(16, 11)
        Me.lblDettagli.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDettagli.Name = "lblDettagli"
        Me.lblDettagli.Size = New System.Drawing.Size(96, 25)
        Me.lblDettagli.TabIndex = 11
        Me.lblDettagli.Text = "lblDettagli"
        Me.lblDettagli.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FrmDettUOP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1197, 299)
        Me.Controls.Add(Me.lblDettagli)
        Me.Controls.Add(Me.DataGridViewUOD)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(1213, 335)
        Me.Name = "FrmDettUOP"
        Me.ShowInTaskbar = False
        Me.Text = "Dettagli Unità Operativa"
        CType(Me.DataGridViewUOD, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGridViewUOD As System.Windows.Forms.DataGridView
    Friend WithEvents lblDettagli As System.Windows.Forms.Label
End Class
