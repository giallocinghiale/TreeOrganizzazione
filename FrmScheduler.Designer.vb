<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmScheduler
    '    Inherits System.Windows.Forms.Form
    Inherits FormPersistente





    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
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

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.  
    'Non modificarla mediante l'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.TreeSchedulazioni = New System.Windows.Forms.TreeView()
        Me.dgvDettaglio = New System.Windows.Forms.DataGridView()
        Me.txtRicerca = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.dgvDettaglio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.TreeSchedulazioni)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.dgvDettaglio)
        Me.SplitContainer1.Size = New System.Drawing.Size(1423, 671)
        Me.SplitContainer1.SplitterDistance = 361
        Me.SplitContainer1.TabIndex = 0
        '
        'TreeSchedulazioni
        '
        Me.TreeSchedulazioni.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TreeSchedulazioni.Location = New System.Drawing.Point(17, 18)
        Me.TreeSchedulazioni.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TreeSchedulazioni.Name = "TreeSchedulazioni"
        Me.TreeSchedulazioni.Size = New System.Drawing.Size(1389, 329)
        Me.TreeSchedulazioni.TabIndex = 0
        '
        'dgvDettaglio
        '
        Me.dgvDettaglio.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDettaglio.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDettaglio.Location = New System.Drawing.Point(16, 16)
        Me.dgvDettaglio.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvDettaglio.Name = "dgvDettaglio"
        Me.dgvDettaglio.RowHeadersWidth = 51
        Me.dgvDettaglio.Size = New System.Drawing.Size(1390, 276)
        Me.dgvDettaglio.TabIndex = 0
        '
        'txtRicerca
        '
        Me.txtRicerca.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtRicerca.Location = New System.Drawing.Point(72, 680)
        Me.txtRicerca.Name = "txtRicerca"
        Me.txtRicerca.Size = New System.Drawing.Size(289, 22)
        Me.txtRicerca.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 683)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 16)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Ricerca"
        '
        'FrmScheduler
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1417, 720)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtRicerca)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmScheduler"
        Me.Text = "Piani Schedulati"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.dgvDettaglio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents TreeSchedulazioni As TreeView
    Friend WithEvents dgvDettaglio As DataGridView

    Friend WithEvents ToolStrip1 As ToolStrip

    Friend WithEvents btnNuovoPiano As ToolStripButton
    Friend WithEvents btnModificaPiano As ToolStripButton
    Friend WithEvents btnCancellaPiano As ToolStripButton
    Friend WithEvents btnRipristinaPiano As ToolStripButton

    Friend WithEvents btnNuovaFase As ToolStripButton
    Friend WithEvents btnModificaFase As ToolStripButton
    Friend WithEvents btnCancellaFase As ToolStripButton
    Friend WithEvents btnRipristinaFase As ToolStripButton

    Friend WithEvents CmsScheduler As ContextMenuStrip

    Friend WithEvents mnuNuovoPiano As ToolStripMenuItem
    Friend WithEvents mnuModificaPiano As ToolStripMenuItem
    Friend WithEvents mnuCancellaPiano As ToolStripMenuItem
    Friend WithEvents mnuRipristinaPiano As ToolStripMenuItem

    Friend WithEvents mnuNuovaFase As ToolStripMenuItem
    Friend WithEvents mnuModificaFase As ToolStripMenuItem
    Friend WithEvents mnuCancellaFase As ToolStripMenuItem
    Friend WithEvents mnuRipristinaFase As ToolStripMenuItem
    Friend WithEvents txtRicerca As TextBox
    Friend WithEvents Label1 As Label
End Class
