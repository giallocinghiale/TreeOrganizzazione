<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmFase

    Inherits FormPersistente

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(
        ByVal disposing As Boolean)

        Try

            If disposing AndAlso
               components IsNot Nothing Then

                components.Dispose()

            End If

        Finally

            MyBase.Dispose(disposing)

        End Try

    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        Me.lblCodiceFase = New Label()
        Me.lblFasePrec = New Label()
        Me.lblDescrizione = New Label()

        Me.txtCodiceFase = New TextBox()
        Me.txtFasePrec = New TextBox()
        Me.txtDescrizione = New TextBox()

        Me.btnOK = New Button()
        Me.btnAnnulla = New Button()

        Me.SuspendLayout()

        '
        'lblCodiceFase
        '
        Me.lblCodiceFase.AutoSize = True
        Me.lblCodiceFase.Location =
            New Point(20, 20)

        Me.lblCodiceFase.Text =
            "Codice Fase"

        '
        'txtCodiceFase
        '
        Me.txtCodiceFase.Location =
            New Point(20, 40)

        Me.txtCodiceFase.Size =
            New Size(250, 22)

        '
        'lblFasePrec
        '
        Me.lblFasePrec.AutoSize = True
        Me.lblFasePrec.Location =
            New Point(20, 80)

        Me.lblFasePrec.Text =
            "Fase Precedente"

        '
        'txtFasePrec
        '
        Me.txtFasePrec.Location =
            New Point(20, 100)

        Me.txtFasePrec.Size =
            New Size(250, 22)

        '
        'lblDescrizione
        '
        Me.lblDescrizione.AutoSize = True
        Me.lblDescrizione.Location =
            New Point(20, 140)

        Me.lblDescrizione.Text =
            "Descrizione"

        '
        'txtDescrizione
        '
        Me.txtDescrizione.Location =
            New Point(20, 160)

        Me.txtDescrizione.Size =
            New Size(500, 22)

        '
        'btnOK
        '
        Me.btnOK.Location =
            New Point(270, 220)

        Me.btnOK.Size =
            New Size(120, 35)

        Me.btnOK.Text =
            "Salva"

        '
        'btnAnnulla
        '
        Me.btnAnnulla.Location =
            New Point(400, 220)

        Me.btnAnnulla.Size =
            New Size(120, 35)

        Me.btnAnnulla.Text =
            "Annulla"

        '
        'FrmFase
        '
        Me.AcceptButton = Me.btnOK
        Me.CancelButton = Me.btnAnnulla

        Me.AutoScaleDimensions =
            New SizeF(8.0!, 16.0!)

        Me.AutoScaleMode =
            AutoScaleMode.Font

        Me.ClientSize =
            New Size(550, 280)

        Me.Controls.Add(Me.lblCodiceFase)
        Me.Controls.Add(Me.txtCodiceFase)

        Me.Controls.Add(Me.lblFasePrec)
        Me.Controls.Add(Me.txtFasePrec)

        Me.Controls.Add(Me.lblDescrizione)
        Me.Controls.Add(Me.txtDescrizione)

        Me.Controls.Add(Me.btnOK)
        Me.Controls.Add(Me.btnAnnulla)

        Me.FormBorderStyle =
            FormBorderStyle.FixedDialog

        Me.MaximizeBox = False
        Me.MinimizeBox = False

        Me.StartPosition =
            FormStartPosition.CenterParent

        Me.Text =
            "Gestione Fase"

        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblCodiceFase As Label
    Friend WithEvents lblFasePrec As Label
    Friend WithEvents lblDescrizione As Label

    Friend WithEvents txtCodiceFase As TextBox
    Friend WithEvents txtFasePrec As TextBox
    Friend WithEvents txtDescrizione As TextBox

    Friend WithEvents btnOK As Button
    Friend WithEvents btnAnnulla As Button

End Class