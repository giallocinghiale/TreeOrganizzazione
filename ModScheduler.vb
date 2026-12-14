Option Strict On
Option Explicit On

Imports System.IO
Imports System.Xml.Serialization
''' <summary>
''' modulo per la gestione dei piani di lavoro e delle fasi di ciascun piano, con salvataggio e caricamento da file XML
''' </summary>
Public Module ModScheduler

#Region "Variabili"

    Private ReadOnly _fileXml As String = MDIParent1.fileSchedulazioni.PercorsoCompletoRemoteFileName
    'Path.Combine(
    '    Application.StartupPath,
    '    "Scheduler.xml")

    Public Property Scheduler As ClassScheduler

#End Region

#Region "Inizializzazione"
    ''' <summary>
    ''' inizializza il modulo caricando i dati dal file XML, se presente, altrimenti crea un nuovo oggetto ClassScheduler vuoto
    ''' </summary>
    Public Sub Inizializza()

        Scheduler = Carica()

    End Sub

#End Region

#Region "File XML"
    ''' <summary>
    ''' carica i dati dal file XML e restituisce un oggetto ClassScheduler, 
    ''' se il file non esiste restituisce un nuovo oggetto ClassScheduler vuoto
    ''' </summary>
    ''' <returns></returns>
    Public Function Carica() As ClassScheduler

        Try

            If Not File.Exists(_fileXml) Then

                Return New ClassScheduler()

            End If

            Dim serializer As New XmlSerializer(
                GetType(ClassScheduler))

            Using fs As New FileStream(
                _fileXml,
                FileMode.Open)

                Return DirectCast(
                    serializer.Deserialize(fs),
                    ClassScheduler)

            End Using

        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Errore caricamento Scheduler.xml",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            Return New ClassScheduler()

        End Try

    End Function

    ''' <summary>
    ''' salva i dati dell'oggetto Scheduler nel file XML, sovrascrivendo il file esistente
    ''' </summary>
    Public Sub Salva()

        Try

            Dim serializer As New XmlSerializer(
                GetType(ClassScheduler))

            Using fs As New FileStream(
                _fileXml,
                FileMode.Create)

                serializer.Serialize(
                    fs,
                    Scheduler)

            End Using

        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Errore salvataggio Scheduler.xml",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

#End Region

#Region "PIANI"
    ''' <summary>
    ''' cerca un piano di lavoro per codice, restituisce Nothing se non trovato
    ''' </summary>
    ''' <param name="codicePiano"></param>
    ''' <returns></returns>
    Public Function TrovaPiano(
        codicePiano As String) As ClassPiano
        Dim tmppiano As ClassPiano
        tmppiano = Scheduler.Piani.Find(
                Function(p) p.CodicePiano.Trim.ToUpper = codicePiano.Trim.ToUpper)
        Return tmppiano
    End Function
    ''' <summary>
    ''' crea un nuovo piano di lavoro con i dati forniti, lo aggiunge alla lista dei piani e salva il file XML. 
    ''' Se il piano esiste già, genera un'eccezione.
    ''' </summary>
    ''' <param name="codicePiano"></param>
    ''' <param name="referente"></param>
    ''' <param name="descrizionePiano"></param>
    ''' <param name="schedule"></param>
    ''' <param name="orario"></param>
    ''' <param name="progetto"></param>
    ''' <param name="note"></param>
    ''' <returns></returns>
    Public Function NuovoPiano(
        codicePiano As String,
        referente As String,
        descrizionePiano As String,
        schedule As String,
        orario As String,
        progetto As String,
        note As String) As ClassPiano

        If TrovaPiano(codicePiano) IsNot Nothing Then

            Throw New Exception(
                "Piano già presente.")

        End If

        Dim piano As New ClassPiano With {
            .CodicePiano = codicePiano,
            .Referente = referente,
            .DescrizionePiano = descrizionePiano,
            .Schedule = schedule,
            .Orario = orario,
            .Progetto = progetto,
            .Note = note,
        .CreatoDa = Environment.UserName,
            .DataCreazione = Now,
            .DataUltimaModifica = Now,
            .Stato = Enumerazioni.ATTIVO
        }

        Scheduler.Piani.Add(
            piano)

        Salva()

        Return piano

    End Function
    ''' <summary>
    ''' modifica un piano di lavoro esistente aggiornando i campi ModificatoDa e DataUltimaModifica e salva il file XML
    ''' </summary>
    ''' <param name="piano"></param>
    Public Sub ModificaPiano(
        piano As ClassPiano)

        piano.ModificatoDa =
            Environment.UserName

        piano.DataUltimaModifica =
            Now

        Salva()

    End Sub
    ''' <summary>
    ''' cancella un piano di lavoro esistente impostando lo stato a CANCELLATO e aggiornando i campi ModificatoDa e DataUltimaModifica, quindi salva il file XML
    ''' </summary>
    ''' <param name="codicePiano"></param>
    Public Sub CancellaPiano(
        codicePiano As String)

        Dim piano =
            TrovaPiano(
                codicePiano)

        If piano Is Nothing Then Exit Sub

        piano.Cancella(
            Environment.UserName)

        Salva()

    End Sub
    ''' <summary>
    ''' ripristina un piano di lavoro esistente impostando lo stato a ATTIVO e aggiornando i campi ModificatoDa e DataUltimaModifica, quindi salva il file XML
    ''' </summary>
    ''' <param name="codicePiano"></param>
    Public Sub RipristinaPiano(
        codicePiano As String)

        Dim piano =
            TrovaPiano(
                codicePiano)

        If piano Is Nothing Then Exit Sub

        piano.Ripristina(
            Environment.UserName)

        Salva()

    End Sub

#End Region

#Region "FASI"
    ''' <summary>
    ''' cerca la fase di un piano di lavoro per codice, restituisce Nothing se non trovata
    ''' </summary>
    ''' <param name="codicePiano"></param>
    ''' <param name="codiceFase"></param>
    ''' <returns></returns>
    Public Function TrovaFase(
        codicePiano As String,
        codiceFase As String) As ClassFase
        Dim tempFase As ClassFase
        Dim piano =
            TrovaPiano(
                codicePiano)

        If piano Is Nothing Then Return Nothing

        tempFase = piano.Fasi.
            FirstOrDefault(Function(f) f.CodiceFase.Trim.ToUpper = codiceFase.Trim.ToUpper)


        Return tempFase

    End Function
    ''' <summary>
    ''' crea una nuova fase per un piano di lavoro esistente, la aggiunge alla lista delle fasi del piano e salva il file XML. 
    ''' Se il piano non esiste o la fase esiste già, genera un'eccezione.
    ''' </summary>
    ''' <param name="codicePiano"></param>
    ''' <param name="codiceFase"></param>
    ''' <param name="fasePrec"></param>
    ''' <param name="descrizione"></param>
    ''' <returns></returns>
    Public Function NuovaFase(
        codicePiano As String,
        codiceFase As String,
        fasePrec As String,
        descrizione As String) As ClassFase

        Dim piano As ClassPiano =
            TrovaPiano(
                codicePiano)

        If piano Is Nothing Then

            Throw New Exception(
                "Piano non trovato.")

        End If

        If TrovaFase(
            codicePiano,
            codiceFase) IsNot Nothing Then

            Throw New Exception(
                "Fase già presente.")

        End If

        Dim fase As New ClassFase With {
            .CodicePiano = codicePiano,
            .CodiceFase = codiceFase,
            .FasePrec = fasePrec,
            .Descrizione = descrizione,
            .CreatoDa = Environment.UserName,
            .DataCreazione = Now,
            .DataUltimaModifica = Now,
            .Stato = Enumerazioni.ATTIVO
        }

        piano.Fasi.Add(
            fase)

        Salva()

        Return fase

    End Function
    ''' <summary>
    ''' modifica una fase esistente aggiornando i campi ModificatoDa e DataUltimaModifica e salva il file XML
    ''' </summary>
    ''' <param name="fase"></param>
    Public Sub ModificaFase(
        fase As ClassFase)

        fase.ModificatoDa =
            Environment.UserName

        fase.DataUltimaModifica =
            Now

        Salva()

    End Sub
    ''' <summary>
    ''' cancella una fase esistente impostando lo stato a CANCELLATO e aggiornando i campi ModificatoDa e DataUltimaModifica, quindi salva il file XML
    ''' </summary>
    ''' <param name="codicePiano"></param>
    ''' <param name="codiceFase"></param>
    Public Sub CancellaFase(
        codicePiano As String,
        codiceFase As String)

        Dim fase =
            TrovaFase(
                codicePiano,
                codiceFase)

        If fase Is Nothing Then Exit Sub

        fase.Cancella(
            Environment.UserName)

        Salva()

    End Sub
    ''' <summary>
    ''' ripristina una fase esistente impostando lo stato a ATTIVO e aggiornando i campi ModificatoDa e DataUltimaModifica, quindi salva il file XML
    ''' </summary>
    ''' <param name="codicePiano"></param>
    ''' <param name="codiceFase"></param>
    Public Sub RipristinaFase(
        codicePiano As String,
        codiceFase As String)

        Dim fase =
            TrovaFase(
                codicePiano,
                codiceFase)

        If fase Is Nothing Then Exit Sub

        fase.Ripristina(
            Environment.UserName)

        Salva()

    End Sub

#End Region

#Region "Utility"
    ''' <summary>
    ''' restituisce l'elenco dei piani di lavoro attivi
    ''' </summary>
    ''' <returns></returns>
    Public Function GetPianiAttivi() As List(Of ClassPiano)

        Return Scheduler.Piani.Where(
                Function(p) p.Stato = Enumerazioni.ATTIVO).
            ToList()

    End Function
    ''' <summary>
    ''' restituisce l'elenco dei piani di lavoro cancellati
    ''' </summary>
    ''' <returns></returns>
    Public Function GetPianiCancellati() As List(Of ClassPiano)

        Return Scheduler.Piani.Where(
                Function(p) p.Stato = Enumerazioni.CANCELLATO).
            ToList()

    End Function

#End Region

End Module