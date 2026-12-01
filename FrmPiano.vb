Option Strict On
Option Explicit On

Public Class FrmPiano

    Public Property Piano As ClassPiano

    Private Sub FrmPiano_Load(
        sender As Object,
        e As EventArgs) Handles MyBase.Load

        If Piano Is Nothing Then Exit Sub

        txtCodicePiano.Text =
            Piano.CodicePiano

        txtReferente.Text =
            Piano.Referente

        txtDescrizionePiano.Text =
            Piano.DescrizionePiano

        cmbSchedule.Text =
            Piano.Schedule

        txtOrario.Text =
            Piano.Orario

        txtProgetto.Text =
            Piano.Progetto

        If Piano.CodicePiano <> "" Then

            txtCodicePiano.Enabled = False

        End If

    End Sub

    Private Sub btnOK_Click(
        sender As Object,
        e As EventArgs) Handles btnOK.Click

        If String.IsNullOrWhiteSpace(
                txtCodicePiano.Text) Then

            MessageBox.Show(
                "Codice Piano obbligatorio")

            Exit Sub

        End If

        If Piano Is Nothing Then

            Piano = New ClassPiano

        End If

        Piano.CodicePiano =
            txtCodicePiano.Text.Trim

        Piano.Referente =
            txtReferente.Text.Trim

        Piano.DescrizionePiano =
            txtDescrizionePiano.Text.Trim

        Piano.Schedule =
            cmbSchedule.Text.Trim

        Piano.Orario =
            txtOrario.Text.Trim

        Piano.Progetto =
            txtProgetto.Text.Trim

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