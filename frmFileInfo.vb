''' <summary>
''' form che espone le informazioni dei file xml caricati in memoria, come percorso, dimensione, data di creazione, tempo di caricamento e numero di record
''' </summary>
Public Class frmFileInfo
    Inherits FormPersistente
    ''' <summary>
    ''' aggiunge informazioni del file xml caricato alla datagrid
    ''' </summary>
    ''' <param name="file">oggetto relativo all'xml caricato</param>
    Private Sub AggiungiFileAlDataGridView(file As ClassFileXML)
        Try

            ' Aggiungi una nuova riga al DataGridView con le informazioni del file
            If file IsNot Nothing Then
                DataGridView1.Rows.Add(file.Descrizione, file.FileName, file.LastWriteTime.ToString("dd/MM/yyyy HH:mm:ss"), file.FileSizeKB, file.TempoLoad, file.Nrecord)
            Else
                'altrimenti logga l'errore e mostra un messaggio di errore
                FrmTree.logger.Error("AggiungiFileAlDataGridView() oggetto del file richiesto isnull")
                MsgBox("Non é stato caricato alcun file")
            End If
        Catch ex As Exception
            FrmTree.logger.Error("AggiungiFileAlDataGridView() Errore durante aggiunta delle informazioni del file al datagridview: " & ex.Message)
            MsgBox("AggiungiFileAlDataGridView() Errore durante aggiunta delle informazioni del file al datagridview: " & ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' inizializza la datagridview che espone i dati degli xml
    ''' </summary>
    Private Sub InizializzaDataGridView()
        Try
            ' Imposta le colonne con relative intestazioni del DataGridView
            With DataGridView1.Columns
                .Add("Tipo", "Tipologia dei dati")
                .Add("FilePath", "Percorso del File")
                .Add("CreationDate", "Data di Creazione")
                .Add("Dimensione", "Dimensione file in kB")
                .Add("TempoCaricamentoFile", "Secondi per caricare il file")
                .Add("N°Record", "Numero di record nel file")
            End With
        Catch ex As Exception
            FrmTree.logger.Error("InizializzaDataGridView() Errore durante inizializzazione DataGridView: " & ex.Message)
            MsgBox("InizializzaDataGridView()  Errore durante il caricamento dei file nel DataGridView: " & ex.Message)
        End Try

    End Sub
    ''' <summary>
    ''' all'apertura del form avvia il caricamento delle info degli xml su datagridview
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FileInfoForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Inizializza il DataGridView
            InizializzaDataGridView()

            ' Aggiungi le righe con i dati
            AggiungiFileAlDataGridView(fileUO)
            AggiungiFileAlDataGridView(fileATTRUO)
            AggiungiFileAlDataGridView(fileDIP)
            AggiungiFileAlDataGridView(fileINC)
            AggiungiFileAlDataGridView(fileALBPROC)
        Catch ex As Exception
            FrmTree.logger.Error("FileInfoForm_Load() Errore durante il caricamento dei file nel DataGridView: " & ex.Message)
            MsgBox("Errore durante il caricamento dei file nel DataGridView: " & ex.Message)
        End Try
    End Sub



    ''' <summary>
    ''' chiude il form al click del tasto chiudi
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub BtnChiudi_Click(sender As Object, e As EventArgs) Handles BtnChiudi.Click
        Me.Visible = False
    End Sub
End Class