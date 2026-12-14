Option Strict On
Option Explicit On

Public Class FrmFase
    Inherits FormPersistente
    Public Property Fase As ClassFase

    ''' <summary>
    ''' apri la finestra di dialogo per la gestione della fase, se la fase è nulla viene creata una nuova fase, altrimenti vengono caricati i dati della fase esistente
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FrmFase_Load(
        sender As Object,
        e As EventArgs) Handles MyBase.Load

        'se non c'é alcuna fase da modificare, esci dalla subroutine
        If Fase Is Nothing Then Exit Sub

        'compila i campi della finestra di dialogo con i dati della fase esistente
        txtCodiceFase.Text =
            Fase.CodiceFase

        txtFasePrec.Text =
            Fase.FasePrec

        txtDescrizione.Text =
            Fase.Descrizione

        'se la fase esistente ha un codice, disabilita il campo di testo per il codice della fase per evitare modifiche
        If Fase.CodiceFase <> "" Then

            txtCodiceFase.Enabled = False

        End If

    End Sub
    ''' <summary>
    ''' gestisce il click sul pulsante OK, valida i dati inseriti e aggiorna la proprietà Fase con i nuovi valori
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub BtnOK_Click(
        sender As Object,
        e As EventArgs) Handles btnOK.Click

        'avvisa l'utente se il campo Codice Fase è vuoto o contiene solo spazi bianchi, e interrompe l'esecuzione della subroutine
        If String.IsNullOrWhiteSpace(
            txtCodiceFase.Text) Then

            MessageBox.Show(
                "Codice Fase obbligatorio")

            Exit Sub

        End If
        'se la proprietà Fase è nulla, crea una nuova istanza di ClassFase
        If Fase Is Nothing Then

            Fase = New ClassFase

        End If

        'aggiorna i valori della proprietà Fase con i dati inseriti dall'utente nella finestra di dialogo
        Fase.CodiceFase =
            txtCodiceFase.Text.Trim()

        Fase.FasePrec =
            txtFasePrec.Text.Trim()

        Fase.Descrizione =
            txtDescrizione.Text.Trim()

        DialogResult = DialogResult.OK

        Close()

    End Sub
    ''' <summary>
    ''' chiude la finestra di dialogo senza salvare le modifiche, impostando il DialogResult su Cancel
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub BtnAnnulla_Click(
        sender As Object,
        e As EventArgs) Handles btnAnnulla.Click

        DialogResult = DialogResult.Cancel

        Close()

    End Sub

End Class