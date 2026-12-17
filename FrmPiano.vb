Option Strict On
Option Explicit On

Public Class FrmPiano
    Inherits FormPersistente
    Public Property Piano As ClassPiano

    Private Sub CaricaProgetti()

        cmbProgetto.DataSource = Nothing
        cmbProgetto.Items.Clear()

        If ModScheduler.Scheduler Is Nothing Then

            ModScheduler.Inizializza()

        End If

        If ModScheduler.Scheduler Is Nothing Then
            MessageBox.Show("Scheduler non inizializzato")
            Exit Sub
        End If

        Dim progetti As New List(Of String)

        For Each piano As ClassPiano In ModScheduler.Scheduler.Piani

            Dim nomeProgetto As String =
            If(piano.Progetto, "").Trim()

            Debug.Print(
            "Piano: " & piano.CodicePiano &
            " - Progetto: [" & nomeProgetto & "]")

            If nomeProgetto = "" Then Continue For

            If Not progetti.Exists(
            Function(p) String.Equals(
                p,
                nomeProgetto,
                StringComparison.OrdinalIgnoreCase)) Then

                progetti.Add(nomeProgetto)

            End If

        Next

        progetti.Sort(StringComparer.CurrentCultureIgnoreCase)

        cmbProgetto.Items.AddRange(progetti.ToArray())

        Debug.Print(
        "Piani caricati: " &
        ModScheduler.Scheduler.Piani.Count.ToString())

        Debug.Print(
        "Progetti caricati: " &
        cmbProgetto.Items.Count.ToString())

    End Sub

    Private Sub FrmPiano_Load(
    sender As Object,
    e As EventArgs) Handles MyBase.Load

        cmbProgetto.DropDownStyle = ComboBoxStyle.DropDown

        cmbProgetto.AutoCompleteMode =
        AutoCompleteMode.SuggestAppend

        cmbProgetto.AutoCompleteSource =
        AutoCompleteSource.ListItems

        CaricaProgetti()

        If Piano IsNot Nothing Then

            txtCodicePiano.Text = Piano.CodicePiano
            txtReferente.Text = Piano.Referente
            txtDescrizionePiano.Text = Piano.DescrizionePiano
            cmbSchedule.Text = Piano.Schedule
            txtOrario.Text = Piano.Orario
            cmbProgetto.Text = Piano.Progetto

        End If

    End Sub

    'Private Sub FrmPiano_Load(
    '    sender As Object,
    '    e As EventArgs) Handles MyBase.Load

    '    If Piano Is Nothing Then Exit Sub

    '    txtCodicePiano.Text =
    '        Piano.CodicePiano

    '    txtReferente.Text =
    '        Piano.Referente

    '    txtDescrizionePiano.Text =
    '        Piano.DescrizionePiano

    '    cmbSchedule.Text =
    '        Piano.Schedule

    '    txtOrario.Text =
    '        Piano.Orario

    '    '  txtProgetto.Text = Piano.Progetto
    '    cmbProgetto.Text = Piano.Progetto

    '    If Piano.CodicePiano <> "" Then

    '        txtCodicePiano.Enabled = False

    '    End If

    '    If Piano.Note <> "" Then
    '        txtNote.text = Piano.Note
    '    End If
    'End Sub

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

        'Piano.Progetto =
        '    txtProgetto.Text.Trim
        Piano.Progetto = cmbProgetto.Text.Trim()

        Piano.Note = txtNote.Text

        DialogResult = DialogResult.OK

        Close()

    End Sub

    Private Sub btnAnnulla_Click(
        sender As Object,
        e As EventArgs) Handles btnAnnulla.Click

        DialogResult = DialogResult.Cancel

        Close()

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblNote.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtNote.TextChanged

    End Sub
End Class