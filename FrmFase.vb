Option Strict On
Option Explicit On

Public Class FrmFase
    Inherits FormPersistente
    Public Property Fase As ClassFase

    Private Sub FrmFase_Load(
        sender As Object,
        e As EventArgs) Handles MyBase.Load

        If Fase Is Nothing Then Exit Sub

        txtCodiceFase.Text =
            Fase.CodiceFase

        txtFasePrec.Text =
            Fase.FasePrec

        txtDescrizione.Text =
            Fase.Descrizione

        If Fase.CodiceFase <> "" Then

            txtCodiceFase.Enabled = False

        End If

    End Sub

    Private Sub btnOK_Click(
        sender As Object,
        e As EventArgs) Handles btnOK.Click

        If String.IsNullOrWhiteSpace(
            txtCodiceFase.Text) Then

            MessageBox.Show(
                "Codice Fase obbligatorio")

            Exit Sub

        End If

        If Fase Is Nothing Then

            Fase = New ClassFase

        End If

        Fase.CodiceFase =
            txtCodiceFase.Text.Trim()

        Fase.FasePrec =
            txtFasePrec.Text.Trim()

        Fase.Descrizione =
            txtDescrizione.Text.Trim()

        DialogResult = DialogResult.OK

        Close()

    End Sub

    Private Sub btnAnnulla_Click(
        sender As Object,
        e As EventArgs) Handles btnAnnulla.Click

        DialogResult = DialogResult.Cancel

        Close()

    End Sub

End Class