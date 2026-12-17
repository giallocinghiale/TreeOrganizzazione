<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPiano

    Inherits FormPersistente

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblCodicePiano = New System.Windows.Forms.Label()
        Me.lblReferente = New System.Windows.Forms.Label()
        Me.lblDescrizionePiano = New System.Windows.Forms.Label()
        Me.lblSchedule = New System.Windows.Forms.Label()
        Me.lblOrario = New System.Windows.Forms.Label()
        Me.lblProgetto = New System.Windows.Forms.Label()
        Me.txtCodicePiano = New System.Windows.Forms.TextBox()
        Me.txtReferente = New System.Windows.Forms.TextBox()
        Me.txtDescrizionePiano = New System.Windows.Forms.TextBox()
        Me.cmbSchedule = New System.Windows.Forms.ComboBox()
        Me.txtOrario = New System.Windows.Forms.TextBox()
        'Me.txtProgetto = New System.Windows.Forms.TextBox()
        Me.cmbProgetto = New System.Windows.Forms.ComboBox()
        Me.btnOK = New System.Windows.Forms.Button()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        Me.txtNote = New System.Windows.Forms.TextBox()
        Me.lblNote = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblCodicePiano
        '
        Me.lblCodicePiano.AutoSize = True
        Me.lblCodicePiano.Location = New System.Drawing.Point(20, 20)
        Me.lblCodicePiano.Name = "lblCodicePiano"
        Me.lblCodicePiano.Size = New System.Drawing.Size(88, 16)
        Me.lblCodicePiano.TabIndex = 0
        Me.lblCodicePiano.Text = "Codice Piano"
        '
        'lblReferente
        '
        Me.lblReferente.AutoSize = True
        Me.lblReferente.Location = New System.Drawing.Point(20, 75)
        Me.lblReferente.Name = "lblReferente"
        Me.lblReferente.Size = New System.Drawing.Size(66, 16)
        Me.lblReferente.TabIndex = 2
        Me.lblReferente.Text = "Referente"
        '
        'lblDescrizionePiano
        '
        Me.lblDescrizionePiano.AutoSize = True
        Me.lblDescrizionePiano.Location = New System.Drawing.Point(20, 130)
        Me.lblDescrizionePiano.Name = "lblDescrizionePiano"
        Me.lblDescrizionePiano.Size = New System.Drawing.Size(116, 16)
        Me.lblDescrizionePiano.TabIndex = 4
        Me.lblDescrizionePiano.Text = "Descrizione Piano"
        '
        'lblSchedule
        '
        Me.lblSchedule.AutoSize = True
        Me.lblSchedule.Location = New System.Drawing.Point(20, 185)
        Me.lblSchedule.Name = "lblSchedule"
        Me.lblSchedule.Size = New System.Drawing.Size(64, 16)
        Me.lblSchedule.TabIndex = 6
        Me.lblSchedule.Text = "Schedule"
        '
        'lblOrario
        '
        Me.lblOrario.AutoSize = True
        Me.lblOrario.Location = New System.Drawing.Point(240, 185)
        Me.lblOrario.Name = "lblOrario"
        Me.lblOrario.Size = New System.Drawing.Size(44, 16)
        Me.lblOrario.TabIndex = 8
        Me.lblOrario.Text = "Orario"
        '
        'lblProgetto
        '
        Me.lblProgetto.AutoSize = True
        Me.lblProgetto.Location = New System.Drawing.Point(20, 245)
        Me.lblProgetto.Name = "lblProgetto"
        Me.lblProgetto.Size = New System.Drawing.Size(58, 16)
        Me.lblProgetto.TabIndex = 10
        Me.lblProgetto.Text = "Progetto"
        '
        'txtCodicePiano
        '
        Me.txtCodicePiano.Location = New System.Drawing.Point(20, 40)
        Me.txtCodicePiano.Name = "txtCodicePiano"
        Me.txtCodicePiano.Size = New System.Drawing.Size(250, 22)
        Me.txtCodicePiano.TabIndex = 1
        '
        'txtReferente
        '
        Me.txtReferente.Location = New System.Drawing.Point(20, 95)
        Me.txtReferente.Name = "txtReferente"
        Me.txtReferente.Size = New System.Drawing.Size(400, 22)
        Me.txtReferente.TabIndex = 3
        '
        'txtDescrizionePiano
        '
        Me.txtDescrizionePiano.Location = New System.Drawing.Point(20, 150)
        Me.txtDescrizionePiano.Name = "txtDescrizionePiano"
        Me.txtDescrizionePiano.Size = New System.Drawing.Size(600, 22)
        Me.txtDescrizionePiano.TabIndex = 5
        '
        'cmbSchedule
        '
        Me.cmbSchedule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSchedule.FormattingEnabled = True
        Me.cmbSchedule.Items.AddRange(New Object() {"5 su 7", "6 su 7", "7 su 7", "Settimanale", "Mensile", "On Demand"})
        Me.cmbSchedule.Location = New System.Drawing.Point(20, 205)
        Me.cmbSchedule.Name = "cmbSchedule"
        Me.cmbSchedule.Size = New System.Drawing.Size(200, 24)
        Me.cmbSchedule.TabIndex = 7
        '
        'txtOrario
        '
        Me.txtOrario.Location = New System.Drawing.Point(240, 205)
        Me.txtOrario.Name = "txtOrario"
        Me.txtOrario.Size = New System.Drawing.Size(80, 22)
        Me.txtOrario.TabIndex = 9
        '
        ''txtProgetto
        ''
        'Me.txtProgetto.Location = New System.Drawing.Point(20, 265)
        'Me.txtProgetto.Name = "txtProgetto"
        'Me.txtProgetto.Size = New System.Drawing.Size(600, 22)
        'Me.txtProgetto.TabIndex = 11
        '
        ' cmbProgetto
        '
        Me.cmbProgetto.FormattingEnabled = True

        Me.cmbProgetto.DropDownStyle =
    System.Windows.Forms.ComboBoxStyle.DropDown

        Me.cmbProgetto.AutoCompleteMode =
    System.Windows.Forms.AutoCompleteMode.SuggestAppend

        Me.cmbProgetto.AutoCompleteSource =
    System.Windows.Forms.AutoCompleteSource.ListItems

        Me.cmbProgetto.Location =
    New System.Drawing.Point(20, 265)

        Me.cmbProgetto.Name = "cmbProgetto"

        Me.cmbProgetto.Size =
    New System.Drawing.Size(600, 24)

        Me.cmbProgetto.TabIndex = 11


        '
        'btnOK
        '
        Me.btnOK.Location = New System.Drawing.Point(358, 424)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(120, 35)
        Me.btnOK.TabIndex = 12
        Me.btnOK.Text = "Salva"
        Me.btnOK.UseVisualStyleBackColor = True
        '
        'btnAnnulla
        '
        Me.btnAnnulla.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnAnnulla.Location = New System.Drawing.Point(500, 424)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(120, 35)
        Me.btnAnnulla.TabIndex = 13
        Me.btnAnnulla.Text = "Annulla"
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'txtNote
        '
        Me.txtNote.Location = New System.Drawing.Point(20, 335)
        Me.txtNote.Name = "txtNote"
        Me.txtNote.Size = New System.Drawing.Size(600, 22)
        Me.txtNote.TabIndex = 15
        '
        'lblNote
        '
        Me.lblNote.AutoSize = True
        Me.lblNote.Location = New System.Drawing.Point(20, 315)
        Me.lblNote.Name = "lblNote"
        Me.lblNote.Size = New System.Drawing.Size(36, 16)
        Me.lblNote.TabIndex = 14
        Me.lblNote.Text = "Note"
        '
        'FrmPiano
        '
        Me.AcceptButton = Me.btnOK
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnAnnulla
        Me.ClientSize = New System.Drawing.Size(650, 482)
        Me.Controls.Add(Me.txtNote)
        Me.Controls.Add(Me.lblNote)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Controls.Add(Me.btnOK)
        'Me.Controls.Add(Me.txtProgetto)
        Me.Controls.Add(Me.cmbProgetto)
        Me.Controls.Add(Me.lblProgetto)
        Me.Controls.Add(Me.txtOrario)
        Me.Controls.Add(Me.lblOrario)
        Me.Controls.Add(Me.cmbSchedule)
        Me.Controls.Add(Me.lblSchedule)
        Me.Controls.Add(Me.txtDescrizionePiano)
        Me.Controls.Add(Me.lblDescrizionePiano)
        Me.Controls.Add(Me.txtReferente)
        Me.Controls.Add(Me.lblReferente)
        Me.Controls.Add(Me.txtCodicePiano)
        Me.Controls.Add(Me.lblCodicePiano)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPiano"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Gestione Piano"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblCodicePiano As Label
    Friend WithEvents lblReferente As Label
    Friend WithEvents lblDescrizionePiano As Label
    Friend WithEvents lblSchedule As Label
    Friend WithEvents lblOrario As Label
    Friend WithEvents lblProgetto As Label

    Friend WithEvents txtCodicePiano As TextBox
    Friend WithEvents txtReferente As TextBox
    Friend WithEvents txtDescrizionePiano As TextBox
    Friend WithEvents cmbSchedule As ComboBox
    Friend WithEvents txtOrario As TextBox
    Friend WithEvents cmbProgetto As ComboBox
    Friend WithEvents btnOK As Button
    Friend WithEvents btnAnnulla As Button
    Friend WithEvents txtNote As TextBox
    Friend WithEvents lblNote As Label
End Class