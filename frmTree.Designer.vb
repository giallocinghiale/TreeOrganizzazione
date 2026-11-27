<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmTree
    'Inherits System.Windows.Forms.Form
    Inherits FormPersistente

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    'Non modificarla nell'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ExportUOPToExcel = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportRamoToExcel = New System.Windows.Forms.ToolStripMenuItem()
        Me.EsportaRamoStrutturaInExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.CopiaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UOPcodiceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UOPidToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UOPdescriToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.IDcedToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPageUO = New System.Windows.Forms.TabPage()
        Me.SplitContainerUO = New System.Windows.Forms.SplitContainer()
        Me.TreeOrg = New System.Windows.Forms.TreeView()
        Me.DataGridDipendenti = New System.Windows.Forms.DataGridView()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtNUopSottostanti = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtUOPidSphera = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtNumMatrUOP = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.searchTeams = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ComboBoxProfiliGlobali = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.searchDIP = New System.Windows.Forms.TextBox()
        Me.searchUOP = New System.Windows.Forms.TextBox()
        Me.TabPageProcess = New System.Windows.Forms.TabPage()
        Me.SplitContainerProcess = New System.Windows.Forms.SplitContainer()
        Me.TreeProcess = New System.Windows.Forms.TreeView()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.textProcesso = New System.Windows.Forms.TextBox()
        Me.BindingDipendentiUOP = New System.Windows.Forms.BindingSource(Me.components)
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TabPageUO.SuspendLayout()
        CType(Me.SplitContainerUO, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainerUO.Panel1.SuspendLayout()
        Me.SplitContainerUO.Panel2.SuspendLayout()
        Me.SplitContainerUO.SuspendLayout()
        CType(Me.DataGridDipendenti, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.TabPageProcess.SuspendLayout()
        CType(Me.SplitContainerProcess, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainerProcess.Panel1.SuspendLayout()
        Me.SplitContainerProcess.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.BindingDipendentiUOP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip2.SuspendLayout()
        Me.SuspendLayout()
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExportUOPToExcel, Me.ExportRamoToExcel, Me.EsportaRamoStrutturaInExcelToolStripMenuItem, Me.ToolStripMenuItem2, Me.CopiaToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(367, 154)
        '
        'ExportUOPToExcel
        '
        Me.ExportUOPToExcel.Image = Global.TreeOrganizzazione.My.Resources.Resources.xls
        Me.ExportUOPToExcel.Name = "ExportUOPToExcel"
        Me.ExportUOPToExcel.Size = New System.Drawing.Size(366, 30)
        Me.ExportUOPToExcel.Text = "Esporta Utenti UOP in Excel"
        '
        'ExportRamoToExcel
        '
        Me.ExportRamoToExcel.Image = Global.TreeOrganizzazione.My.Resources.Resources.xls
        Me.ExportRamoToExcel.Name = "ExportRamoToExcel"
        Me.ExportRamoToExcel.Size = New System.Drawing.Size(366, 30)
        Me.ExportRamoToExcel.Text = "Esporta Ramo Struttura con Utenti in Excel"
        '
        'EsportaRamoStrutturaInExcelToolStripMenuItem
        '
        Me.EsportaRamoStrutturaInExcelToolStripMenuItem.Image = Global.TreeOrganizzazione.My.Resources.Resources.xls
        Me.EsportaRamoStrutturaInExcelToolStripMenuItem.Name = "EsportaRamoStrutturaInExcelToolStripMenuItem"
        Me.EsportaRamoStrutturaInExcelToolStripMenuItem.Size = New System.Drawing.Size(366, 30)
        Me.EsportaRamoStrutturaInExcelToolStripMenuItem.Text = "Esporta Ramo Struttura in Excel"
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(366, 30)
        Me.ToolStripMenuItem2.Text = "Mostra Processi associati"
        '
        'CopiaToolStripMenuItem
        '
        Me.CopiaToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UOPcodiceToolStripMenuItem, Me.UOPidToolStripMenuItem, Me.UOPdescriToolStripMenuItem, Me.IDcedToolStripMenuItem})
        Me.CopiaToolStripMenuItem.Name = "CopiaToolStripMenuItem"
        Me.CopiaToolStripMenuItem.Size = New System.Drawing.Size(366, 30)
        Me.CopiaToolStripMenuItem.Text = "Copia"
        '
        'UOPcodiceToolStripMenuItem
        '
        Me.UOPcodiceToolStripMenuItem.Name = "UOPcodiceToolStripMenuItem"
        Me.UOPcodiceToolStripMenuItem.Size = New System.Drawing.Size(164, 26)
        Me.UOPcodiceToolStripMenuItem.Text = "UOPcodice"
        '
        'UOPidToolStripMenuItem
        '
        Me.UOPidToolStripMenuItem.Name = "UOPidToolStripMenuItem"
        Me.UOPidToolStripMenuItem.Size = New System.Drawing.Size(164, 26)
        Me.UOPidToolStripMenuItem.Text = "UOPid"
        '
        'UOPdescriToolStripMenuItem
        '
        Me.UOPdescriToolStripMenuItem.Name = "UOPdescriToolStripMenuItem"
        Me.UOPdescriToolStripMenuItem.Size = New System.Drawing.Size(164, 26)
        Me.UOPdescriToolStripMenuItem.Text = "UOPdescri"
        '
        'IDcedToolStripMenuItem
        '
        Me.IDcedToolStripMenuItem.Name = "IDcedToolStripMenuItem"
        Me.IDcedToolStripMenuItem.Size = New System.Drawing.Size(164, 26)
        Me.IDcedToolStripMenuItem.Text = "IDced"
        '
        'TabControl1
        '
        Me.TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabControl1.Controls.Add(Me.TabPageUO)
        Me.TabControl1.Controls.Add(Me.TabPageProcess)
        Me.TabControl1.Location = New System.Drawing.Point(12, 12)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(966, 762)
        Me.TabControl1.TabIndex = 15
        '
        'TabPageUO
        '
        Me.TabPageUO.Controls.Add(Me.SplitContainerUO)
        Me.TabPageUO.Controls.Add(Me.GroupBox2)
        Me.TabPageUO.Controls.Add(Me.GroupBox1)
        Me.TabPageUO.Location = New System.Drawing.Point(4, 25)
        Me.TabPageUO.Name = "TabPageUO"
        Me.TabPageUO.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPageUO.Size = New System.Drawing.Size(958, 733)
        Me.TabPageUO.TabIndex = 0
        Me.TabPageUO.Text = "Organigramma"
        Me.TabPageUO.UseVisualStyleBackColor = True
        '
        'SplitContainerUO
        '
        Me.SplitContainerUO.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SplitContainerUO.Location = New System.Drawing.Point(6, 5)
        Me.SplitContainerUO.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.SplitContainerUO.Name = "SplitContainerUO"
        Me.SplitContainerUO.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainerUO.Panel1
        '
        Me.SplitContainerUO.Panel1.Controls.Add(Me.TreeOrg)
        '
        'SplitContainerUO.Panel2
        '
        Me.SplitContainerUO.Panel2.Controls.Add(Me.DataGridDipendenti)
        Me.SplitContainerUO.Size = New System.Drawing.Size(924, 576)
        Me.SplitContainerUO.SplitterDistance = 282
        Me.SplitContainerUO.TabIndex = 17
        '
        'TreeOrg
        '
        Me.TreeOrg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TreeOrg.HideSelection = False
        Me.TreeOrg.Location = New System.Drawing.Point(0, 0)
        Me.TreeOrg.Margin = New System.Windows.Forms.Padding(4)
        Me.TreeOrg.Name = "TreeOrg"
        Me.TreeOrg.Size = New System.Drawing.Size(924, 282)
        Me.TreeOrg.TabIndex = 7
        '
        'DataGridDipendenti
        '
        Me.DataGridDipendenti.AllowUserToAddRows = False
        Me.DataGridDipendenti.AllowUserToDeleteRows = False
        Me.DataGridDipendenti.AllowUserToOrderColumns = True
        Me.DataGridDipendenti.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridDipendenti.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText
        Me.DataGridDipendenti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridDipendenti.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridDipendenti.Location = New System.Drawing.Point(0, 0)
        Me.DataGridDipendenti.Margin = New System.Windows.Forms.Padding(4)
        Me.DataGridDipendenti.Name = "DataGridDipendenti"
        Me.DataGridDipendenti.ReadOnly = True
        Me.DataGridDipendenti.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        Me.DataGridDipendenti.RowHeadersWidth = 62
        Me.DataGridDipendenti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DataGridDipendenti.Size = New System.Drawing.Size(924, 290)
        Me.DataGridDipendenti.TabIndex = 8
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.txtNUopSottostanti)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.txtUOPidSphera)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.txtNumMatrUOP)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Location = New System.Drawing.Point(314, 597)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox2.Size = New System.Drawing.Size(250, 129)
        Me.GroupBox2.TabIndex = 16
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Dettagli"
        '
        'txtNUopSottostanti
        '
        Me.txtNUopSottostanti.Location = New System.Drawing.Point(130, 53)
        Me.txtNUopSottostanti.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNUopSottostanti.Name = "txtNUopSottostanti"
        Me.txtNUopSottostanti.ReadOnly = True
        Me.txtNUopSottostanti.Size = New System.Drawing.Size(86, 22)
        Me.txtNUopSottostanti.TabIndex = 18
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(9, 59)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(99, 16)
        Me.Label6.TabIndex = 17
        Me.Label6.Text = "UOP sottostanti"
        '
        'txtUOPidSphera
        '
        Me.txtUOPidSphera.Location = New System.Drawing.Point(129, 21)
        Me.txtUOPidSphera.Margin = New System.Windows.Forms.Padding(4)
        Me.txtUOPidSphera.Name = "txtUOPidSphera"
        Me.txtUOPidSphera.ReadOnly = True
        Me.txtUOPidSphera.Size = New System.Drawing.Size(86, 22)
        Me.txtUOPidSphera.TabIndex = 16
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(9, 27)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 16)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "IDCed"
        '
        'txtNumMatrUOP
        '
        Me.txtNumMatrUOP.Location = New System.Drawing.Point(130, 87)
        Me.txtNumMatrUOP.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNumMatrUOP.Name = "txtNumMatrUOP"
        Me.txtNumMatrUOP.ReadOnly = True
        Me.txtNumMatrUOP.Size = New System.Drawing.Size(86, 22)
        Me.txtNumMatrUOP.TabIndex = 14
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(9, 93)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(113, 16)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Numero Matricole"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.searchTeams)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.ComboBoxProfiliGlobali)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.searchDIP)
        Me.GroupBox1.Controls.Add(Me.searchUOP)
        Me.GroupBox1.Location = New System.Drawing.Point(17, 604)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Size = New System.Drawing.Size(289, 122)
        Me.GroupBox1.TabIndex = 15
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Ricerca"
        '
        'searchTeams
        '
        Me.searchTeams.Location = New System.Drawing.Point(111, 80)
        Me.searchTeams.Margin = New System.Windows.Forms.Padding(4)
        Me.searchTeams.Name = "searchTeams"
        Me.searchTeams.Size = New System.Drawing.Size(144, 22)
        Me.searchTeams.TabIndex = 17
        Me.searchTeams.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(8, 83)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(37, 16)
        Me.Label7.TabIndex = 16
        Me.Label7.Text = "team"
        '
        'ComboBoxProfiliGlobali
        '
        Me.ComboBoxProfiliGlobali.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxProfiliGlobali.FormattingEnabled = True
        Me.ComboBoxProfiliGlobali.Location = New System.Drawing.Point(156, 118)
        Me.ComboBoxProfiliGlobali.Margin = New System.Windows.Forms.Padding(4)
        Me.ComboBoxProfiliGlobali.Name = "ComboBoxProfiliGlobali"
        Me.ComboBoxProfiliGlobali.Size = New System.Drawing.Size(214, 24)
        Me.ComboBoxProfiliGlobali.TabIndex = 14
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(8, 122)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(133, 16)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "dipendenti per profilo"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 55)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 16)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "unità operative"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 26)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 16)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "dipendente"
        '
        'searchDIP
        '
        Me.searchDIP.Location = New System.Drawing.Point(111, 20)
        Me.searchDIP.Margin = New System.Windows.Forms.Padding(4)
        Me.searchDIP.Name = "searchDIP"
        Me.searchDIP.Size = New System.Drawing.Size(144, 22)
        Me.searchDIP.TabIndex = 11
        '
        'searchUOP
        '
        Me.searchUOP.Location = New System.Drawing.Point(111, 51)
        Me.searchUOP.Margin = New System.Windows.Forms.Padding(4)
        Me.searchUOP.Name = "searchUOP"
        Me.searchUOP.Size = New System.Drawing.Size(144, 22)
        Me.searchUOP.TabIndex = 9
        Me.searchUOP.TabStop = False
        '
        'TabPageProcess
        '
        Me.TabPageProcess.Controls.Add(Me.SplitContainerProcess)
        Me.TabPageProcess.Controls.Add(Me.GroupBox3)
        Me.TabPageProcess.Location = New System.Drawing.Point(4, 25)
        Me.TabPageProcess.Name = "TabPageProcess"
        Me.TabPageProcess.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPageProcess.Size = New System.Drawing.Size(958, 733)
        Me.TabPageProcess.TabIndex = 1
        Me.TabPageProcess.Text = "Albero Processi"
        Me.TabPageProcess.UseVisualStyleBackColor = True
        '
        'SplitContainerProcess
        '
        Me.SplitContainerProcess.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SplitContainerProcess.Location = New System.Drawing.Point(7, 6)
        Me.SplitContainerProcess.Name = "SplitContainerProcess"
        Me.SplitContainerProcess.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainerProcess.Panel1
        '
        Me.SplitContainerProcess.Panel1.Controls.Add(Me.TreeProcess)
        Me.SplitContainerProcess.Size = New System.Drawing.Size(924, 579)
        Me.SplitContainerProcess.SplitterDistance = 396
        Me.SplitContainerProcess.TabIndex = 17
        '
        'TreeProcess
        '
        Me.TreeProcess.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TreeProcess.Location = New System.Drawing.Point(8, 3)
        Me.TreeProcess.Name = "TreeProcess"
        Me.TreeProcess.Size = New System.Drawing.Size(906, 386)
        Me.TreeProcess.TabIndex = 16
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.TextBox1)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Controls.Add(Me.ComboBox1)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.textProcesso)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 592)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox3.Size = New System.Drawing.Size(444, 59)
        Me.GroupBox3.TabIndex = 16
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Ricerca"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(156, 86)
        Me.TextBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(185, 22)
        Me.TextBox1.TabIndex = 17
        Me.TextBox1.TabStop = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(108, 90)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(37, 16)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "team"
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(156, 118)
        Me.ComboBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(214, 24)
        Me.ComboBox1.TabIndex = 14
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(8, 122)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(133, 16)
        Me.Label9.TabIndex = 13
        Me.Label9.Text = "dipendenti per profilo"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(8, 26)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(64, 16)
        Me.Label11.TabIndex = 12
        Me.Label11.Text = "processo"
        '
        'textProcesso
        '
        Me.textProcesso.Location = New System.Drawing.Point(80, 20)
        Me.textProcesso.Margin = New System.Windows.Forms.Padding(4)
        Me.textProcesso.Name = "textProcesso"
        Me.textProcesso.Size = New System.Drawing.Size(340, 22)
        Me.textProcesso.TabIndex = 11
        '
        'BindingDipendentiUOP
        '
        Me.BindingDipendentiUOP.Sort = "Descrizione"
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem1})
        Me.ContextMenuStrip2.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(158, 28)
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(157, 24)
        Me.ToolStripMenuItem1.Text = "Vai a Owner"
        '
        'FrmTree
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(981, 786)
        Me.Controls.Add(Me.TabControl1)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(891, 472)
        Me.Name = "FrmTree"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Tree"
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.TabPageUO.ResumeLayout(False)
        Me.SplitContainerUO.Panel1.ResumeLayout(False)
        Me.SplitContainerUO.Panel2.ResumeLayout(False)
        CType(Me.SplitContainerUO, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerUO.ResumeLayout(False)
        CType(Me.DataGridDipendenti, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.TabPageProcess.ResumeLayout(False)
        Me.SplitContainerProcess.Panel1.ResumeLayout(False)
        CType(Me.SplitContainerProcess, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerProcess.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.BindingDipendentiUOP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ExportUOPToExcel As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ExportRamoToExcel As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CopiaToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UOPcodiceToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UOPidToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UOPdescriToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents IDcedToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EsportaRamoStrutturaInExcelToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents BindingDipendentiUOP As BindingSource
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPageUO As TabPage
    Friend WithEvents TabPageProcess As TabPage
    Friend WithEvents SplitContainerUO As SplitContainer
    Friend WithEvents TreeOrg As TreeView
    Friend WithEvents DataGridDipendenti As DataGridView
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtNUopSottostanti As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtUOPidSphera As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtNumMatrUOP As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents searchTeams As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents ComboBoxProfiliGlobali As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents searchDIP As TextBox
    Friend WithEvents searchUOP As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents textProcesso As TextBox
    Friend WithEvents SplitContainerProcess As SplitContainer
    Friend WithEvents TreeProcess As TreeView
    Friend WithEvents ContextMenuStrip2 As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
End Class
