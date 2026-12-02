<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MDIParent1
    Inherits System.Windows.Forms.Form
    'Inherits FormPersistente

    'Form overrides dispose to clean up the component list.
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


    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer






    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MDIParent1))
        Me.MenuStrip = New System.Windows.Forms.MenuStrip()
        Me.RefreshToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ForzaScaricoNuovoXMLToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PianiSchedulatiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OpzioniToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConnessioneToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DaFilesXmlToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VisualizzazionePersonaleToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ComeDaOrganigrammaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ComeDaSpheraToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UnitaoperativeEPersonaleDaWSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataRiferimentoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UltimiReportGeneratiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.WindowsMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.CascadeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TileVerticalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TileHorizontalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseAllToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ArrangeIconsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ImpostazioniToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabellaFileXMLToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LogUltimiAccessiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PasswordOracleToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusStrip = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolTip = New System.Windows.Forms.ToolTip(Me.components)
        Me.NotifyIcon1 = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.MenuStrip.SuspendLayout()
        Me.StatusStrip.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip
        '
        Me.MenuStrip.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RefreshToolStripMenuItem, Me.PianiSchedulatiToolStripMenuItem, Me.OpzioniToolStripMenuItem, Me.WindowsMenu, Me.HelpToolStripMenuItem, Me.ExitToolStripMenuItem})
        Me.MenuStrip.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip.MdiWindowListItem = Me.WindowsMenu
        Me.MenuStrip.Name = "MenuStrip"
        Me.MenuStrip.Padding = New System.Windows.Forms.Padding(5, 1, 0, 1)
        Me.MenuStrip.Size = New System.Drawing.Size(937, 26)
        Me.MenuStrip.TabIndex = 5
        Me.MenuStrip.Text = "MenuStrip"
        '
        'RefreshToolStripMenuItem
        '
        Me.RefreshToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem1, Me.ForzaScaricoNuovoXMLToolStripMenuItem})
        Me.RefreshToolStripMenuItem.Name = "RefreshToolStripMenuItem"
        Me.RefreshToolStripMenuItem.Size = New System.Drawing.Size(64, 28)
        Me.RefreshToolStripMenuItem.Text = "Carica"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(346, 26)
        Me.ToolStripMenuItem1.Text = "Carica Tasks"
        '
        'ForzaScaricoNuovoXMLToolStripMenuItem
        '
        Me.ForzaScaricoNuovoXMLToolStripMenuItem.Name = "ForzaScaricoNuovoXMLToolStripMenuItem"
        Me.ForzaScaricoNuovoXMLToolStripMenuItem.Size = New System.Drawing.Size(346, 26)
        Me.ForzaScaricoNuovoXMLToolStripMenuItem.Text = "Forza Caricamento Nuovo XML e Tasks"
        '
        'PianiSchedulatiToolStripMenuItem
        '
        Me.PianiSchedulatiToolStripMenuItem.Name = "PianiSchedulatiToolStripMenuItem"
        Me.PianiSchedulatiToolStripMenuItem.Size = New System.Drawing.Size(128, 28)
        Me.PianiSchedulatiToolStripMenuItem.Text = "Piani Schedulati"
        '
        'OpzioniToolStripMenuItem
        '
        Me.OpzioniToolStripMenuItem.Checked = True
        Me.OpzioniToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked
        Me.OpzioniToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ConnessioneToolStripMenuItem, Me.VisualizzazionePersonaleToolStripMenuItem, Me.DataRiferimentoToolStripMenuItem, Me.UltimiReportGeneratiToolStripMenuItem})
        Me.OpzioniToolStripMenuItem.Name = "OpzioniToolStripMenuItem"
        Me.OpzioniToolStripMenuItem.Size = New System.Drawing.Size(75, 28)
        Me.OpzioniToolStripMenuItem.Text = "Opzioni"
        '
        'ConnessioneToolStripMenuItem
        '
        Me.ConnessioneToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DaFilesXmlToolStripMenuItem})
        Me.ConnessioneToolStripMenuItem.Name = "ConnessioneToolStripMenuItem"
        Me.ConnessioneToolStripMenuItem.Size = New System.Drawing.Size(241, 26)
        Me.ConnessioneToolStripMenuItem.Text = "Connessione"
        '
        'DaFilesXmlToolStripMenuItem
        '
        Me.DaFilesXmlToolStripMenuItem.Name = "DaFilesXmlToolStripMenuItem"
        Me.DaFilesXmlToolStripMenuItem.Size = New System.Drawing.Size(190, 26)
        Me.DaFilesXmlToolStripMenuItem.Text = "9 - da files xml"
        '
        'VisualizzazionePersonaleToolStripMenuItem
        '
        Me.VisualizzazionePersonaleToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ComeDaOrganigrammaToolStripMenuItem, Me.ComeDaSpheraToolStripMenuItem, Me.UnitaoperativeEPersonaleDaWSToolStripMenuItem})
        Me.VisualizzazionePersonaleToolStripMenuItem.Name = "VisualizzazionePersonaleToolStripMenuItem"
        Me.VisualizzazionePersonaleToolStripMenuItem.Size = New System.Drawing.Size(241, 26)
        Me.VisualizzazionePersonaleToolStripMenuItem.Text = "Visualizzazione "
        '
        'ComeDaOrganigrammaToolStripMenuItem
        '
        Me.ComeDaOrganigrammaToolStripMenuItem.Checked = True
        Me.ComeDaOrganigrammaToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ComeDaOrganigrammaToolStripMenuItem.Name = "ComeDaOrganigrammaToolStripMenuItem"
        Me.ComeDaOrganigrammaToolStripMenuItem.Size = New System.Drawing.Size(322, 26)
        Me.ComeDaOrganigrammaToolStripMenuItem.Text = "Personale come da Organigramma"
        '
        'ComeDaSpheraToolStripMenuItem
        '
        Me.ComeDaSpheraToolStripMenuItem.Name = "ComeDaSpheraToolStripMenuItem"
        Me.ComeDaSpheraToolStripMenuItem.Size = New System.Drawing.Size(322, 26)
        Me.ComeDaSpheraToolStripMenuItem.Text = "Personale come da Sphera"
        '
        'UnitaoperativeEPersonaleDaWSToolStripMenuItem
        '
        Me.UnitaoperativeEPersonaleDaWSToolStripMenuItem.Name = "UnitaoperativeEPersonaleDaWSToolStripMenuItem"
        Me.UnitaoperativeEPersonaleDaWSToolStripMenuItem.Size = New System.Drawing.Size(322, 26)
        Me.UnitaoperativeEPersonaleDaWSToolStripMenuItem.Text = "Unitaoperative e Personale da WS"
        '
        'DataRiferimentoToolStripMenuItem
        '
        Me.DataRiferimentoToolStripMenuItem.Name = "DataRiferimentoToolStripMenuItem"
        Me.DataRiferimentoToolStripMenuItem.Size = New System.Drawing.Size(241, 26)
        Me.DataRiferimentoToolStripMenuItem.Text = "Data Riferimento"
        '
        'UltimiReportGeneratiToolStripMenuItem
        '
        Me.UltimiReportGeneratiToolStripMenuItem.Name = "UltimiReportGeneratiToolStripMenuItem"
        Me.UltimiReportGeneratiToolStripMenuItem.Size = New System.Drawing.Size(241, 26)
        Me.UltimiReportGeneratiToolStripMenuItem.Text = "Ultimi Report Generati"
        '
        'WindowsMenu
        '
        Me.WindowsMenu.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CascadeToolStripMenuItem, Me.TileVerticalToolStripMenuItem, Me.TileHorizontalToolStripMenuItem, Me.CloseAllToolStripMenuItem, Me.ArrangeIconsToolStripMenuItem})
        Me.WindowsMenu.Name = "WindowsMenu"
        Me.WindowsMenu.Size = New System.Drawing.Size(84, 28)
        Me.WindowsMenu.Text = "&Windows"
        '
        'CascadeToolStripMenuItem
        '
        Me.CascadeToolStripMenuItem.Name = "CascadeToolStripMenuItem"
        Me.CascadeToolStripMenuItem.Size = New System.Drawing.Size(190, 26)
        Me.CascadeToolStripMenuItem.Text = "&Cascade"
        '
        'TileVerticalToolStripMenuItem
        '
        Me.TileVerticalToolStripMenuItem.Name = "TileVerticalToolStripMenuItem"
        Me.TileVerticalToolStripMenuItem.Size = New System.Drawing.Size(190, 26)
        Me.TileVerticalToolStripMenuItem.Text = "Tile &Vertical"
        '
        'TileHorizontalToolStripMenuItem
        '
        Me.TileHorizontalToolStripMenuItem.Name = "TileHorizontalToolStripMenuItem"
        Me.TileHorizontalToolStripMenuItem.Size = New System.Drawing.Size(190, 26)
        Me.TileHorizontalToolStripMenuItem.Text = "Tile &Horizontal"
        '
        'CloseAllToolStripMenuItem
        '
        Me.CloseAllToolStripMenuItem.Name = "CloseAllToolStripMenuItem"
        Me.CloseAllToolStripMenuItem.Size = New System.Drawing.Size(190, 26)
        Me.CloseAllToolStripMenuItem.Text = "C&lose All"
        '
        'ArrangeIconsToolStripMenuItem
        '
        Me.ArrangeIconsToolStripMenuItem.Name = "ArrangeIconsToolStripMenuItem"
        Me.ArrangeIconsToolStripMenuItem.Size = New System.Drawing.Size(190, 26)
        Me.ArrangeIconsToolStripMenuItem.Text = "&Arrange Icons"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AboutToolStripMenuItem, Me.ImpostazioniToolStripMenuItem, Me.LogUltimiAccessiToolStripMenuItem, Me.PasswordOracleToolStripMenuItem})
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(55, 28)
        Me.HelpToolStripMenuItem.Text = "Help"
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(209, 26)
        Me.AboutToolStripMenuItem.Text = "About"
        '
        'ImpostazioniToolStripMenuItem
        '
        Me.ImpostazioniToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TabellaFileXMLToolStripMenuItem})
        Me.ImpostazioniToolStripMenuItem.Name = "ImpostazioniToolStripMenuItem"
        Me.ImpostazioniToolStripMenuItem.Size = New System.Drawing.Size(209, 26)
        Me.ImpostazioniToolStripMenuItem.Text = "Impostazioni"
        '
        'TabellaFileXMLToolStripMenuItem
        '
        Me.TabellaFileXMLToolStripMenuItem.Name = "TabellaFileXMLToolStripMenuItem"
        Me.TabellaFileXMLToolStripMenuItem.Size = New System.Drawing.Size(199, 26)
        Me.TabellaFileXMLToolStripMenuItem.Text = "Tabella File XML"
        '
        'LogUltimiAccessiToolStripMenuItem
        '
        Me.LogUltimiAccessiToolStripMenuItem.Name = "LogUltimiAccessiToolStripMenuItem"
        Me.LogUltimiAccessiToolStripMenuItem.Size = New System.Drawing.Size(209, 26)
        Me.LogUltimiAccessiToolStripMenuItem.Text = "Log ultimi accessi"
        '
        'PasswordOracleToolStripMenuItem
        '
        Me.PasswordOracleToolStripMenuItem.Name = "PasswordOracleToolStripMenuItem"
        Me.PasswordOracleToolStripMenuItem.Size = New System.Drawing.Size(209, 26)
        Me.PasswordOracleToolStripMenuItem.Text = "Password Oracle"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(47, 28)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'StatusStrip
        '
        Me.StatusStrip.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.StatusStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel})
        Me.StatusStrip.Location = New System.Drawing.Point(0, 549)
        Me.StatusStrip.Name = "StatusStrip"
        Me.StatusStrip.Padding = New System.Windows.Forms.Padding(1, 0, 19, 0)
        Me.StatusStrip.Size = New System.Drawing.Size(937, 26)
        Me.StatusStrip.TabIndex = 7
        Me.StatusStrip.Text = "StatusStrip"
        '
        'ToolStripStatusLabel
        '
        Me.ToolStripStatusLabel.Name = "ToolStripStatusLabel"
        Me.ToolStripStatusLabel.Size = New System.Drawing.Size(49, 20)
        Me.ToolStripStatusLabel.Text = "Status"
        '
        'NotifyIcon1
        '
        Me.NotifyIcon1.Icon = CType(resources.GetObject("NotifyIcon1.Icon"), System.Drawing.Icon)
        Me.NotifyIcon1.Text = "TreeOrganizzazione"
        Me.NotifyIcon1.Visible = True
        '
        'ProgressBar1
        '
        Me.ProgressBar1.BackColor = System.Drawing.SystemColors.Control
        Me.ProgressBar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ProgressBar1.ForeColor = System.Drawing.SystemColors.Control
        Me.ProgressBar1.Location = New System.Drawing.Point(0, 529)
        Me.ProgressBar1.Margin = New System.Windows.Forms.Padding(4)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(937, 20)
        Me.ProgressBar1.TabIndex = 9
        Me.ProgressBar1.Visible = False
        '
        'MDIParent1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(937, 575)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.MenuStrip)
        Me.Controls.Add(Me.StatusStrip)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MinimumSize = New System.Drawing.Size(953, 612)
        Me.Name = "MDIParent1"
        Me.Text = "TreeOrganizzazione"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip.ResumeLayout(False)
        Me.MenuStrip.PerformLayout()
        Me.StatusStrip.ResumeLayout(False)
        Me.StatusStrip.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ArrangeIconsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CloseAllToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents WindowsMenu As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CascadeToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents TileVerticalToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents TileHorizontalToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolTip As System.Windows.Forms.ToolTip
    Friend WithEvents ToolStripStatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents MenuStrip As System.Windows.Forms.MenuStrip
    Friend WithEvents RefreshToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OpzioniToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents VisualizzazionePersonaleToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ComeDaOrganigrammaToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ComeDaSpheraToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ConnessioneToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents NotifyIcon1 As System.Windows.Forms.NotifyIcon
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents DataRiferimentoToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ImpostazioniToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UltimiReportGeneratiToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UnitaoperativeEPersonaleDaWSToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DaFilesXmlToolStripMenuItem As ToolStripMenuItem
    Public WithEvents StatusStrip As StatusStrip
    Friend WithEvents TabellaFileXMLToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogUltimiAccessiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PasswordOracleToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ForzaScaricoNuovoXMLToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents PianiSchedulatiToolStripMenuItem As ToolStripMenuItem
End Class
