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
        'carica i dati dal file XML e assegna l'oggetto ClassScheduler alla proprietà Scheduler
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

            'se il file XML non esiste, restituisce un nuovo oggetto ClassScheduler vuoto
            If Not File.Exists(_fileXml) Then

                Return New ClassScheduler()

            End If
            'crea un oggetto XmlSerializer per deserializzare il file XML in un oggetto ClassScheduler
            Dim serializer As New XmlSerializer(
                GetType(ClassScheduler))
            'usa un blocco Using per aprire un FileStream in modalità Open, che legge il file XML esistente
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
            'crea un oggetto XmlSerializer per serializzare l'oggetto Scheduler in formato XML
            Dim serializer As New XmlSerializer(
                GetType(ClassScheduler))
            'usa un blocco Using per aprire un FileStream in modalità Create, che crea o sovrascrive il file XML
            Using fs As New FileStream(
                _fileXml,
                FileMode.Create)
                'serializza l'oggetto Scheduler nel FileStream, scrivendo i dati nel file XML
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
        'usa il metodo Find della lista dei piani per cercare un piano con il codice fornito,
        'ignorando spazi e maiuscole/minuscole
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
        'cerca se esiste già un piano con lo stesso codice
        If TrovaPiano(codicePiano) IsNot Nothing Then

            Throw New Exception(
                "Piano già presente.")

        End If
        'se non esiste, crea un nuovo oggetto ClassPiano con i dati forniti e i campi di creazione e stato impostati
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

        'aggiunge il nuovo piano alla lista dei piani dello scheduler
        Scheduler.Piani.Add(
            piano)
        'salva i dati aggiornati nel file XML
        Salva()

        Return piano

    End Function
    ''' <summary>
    ''' modifica un piano di lavoro esistente aggiornando i campi ModificatoDa e DataUltimaModifica e salva il file XML
    ''' </summary>
    ''' <param name="piano"></param>
    Public Sub ModificaPiano(
        piano As ClassPiano)
        'imposta il campo ModificatoDa con il nome dell'utente corrente
        piano.ModificatoDa =
            Environment.UserName
        'imposta il campo DataUltimaModifica con la data e ora corrente
        piano.DataUltimaModifica =
            Now
        'salva i dati aggiornati nel file XML
        Salva()

    End Sub
    ''' <summary>
    ''' cancella un piano di lavoro esistente impostando lo stato a CANCELLATO e aggiornando i campi ModificatoDa e DataUltimaModifica, quindi salva il file XML
    ''' </summary>
    ''' <param name="codicePiano"></param>
    Public Sub CancellaPiano(
        codicePiano As String)
        'cerca il piano di lavoro per codice
        Dim piano =
            TrovaPiano(
                codicePiano)
        'se il piano non esiste, esce dalla subroutine senza fare nulla
        If piano Is Nothing Then Exit Sub
        'imposta lo stato del piano a CANCELLATO e aggiorna i campi ModificatoDa e DataUltimaModifica con l'utente corrente e la data/ora corrente
        piano.Cancella(
            Environment.UserName)
        'salva i dati aggiornati nel file XML
        Salva()

    End Sub
    ''' <summary>
    ''' ripristina un piano di lavoro esistente impostando lo stato a ATTIVO e aggiornando i campi ModificatoDa e DataUltimaModifica, quindi salva il file XML
    ''' </summary>
    ''' <param name="codicePiano"></param>
    Public Sub RipristinaPiano(
        codicePiano As String)
        'cerca il piano di lavoro per codice
        Dim piano =
            TrovaPiano(
                codicePiano)
        'se il piano non esiste, esce dalla subroutine senza fare nulla
        If piano Is Nothing Then Exit Sub

        'imposta lo stato del piano a ATTIVO e aggiorna i campi ModificatoDa e DataUltimaModifica con l'utente corrente e la data/ora corrente
        piano.Ripristina(
            Environment.UserName)
        'salva i dati aggiornati nel file XML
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
        'cerca il piano di lavoro per codice
        Dim piano =
            TrovaPiano(
                codicePiano)
        'se il piano non esiste, restituisce Nothing
        If piano Is Nothing Then Return Nothing

        'cerca la fase nella lista delle fasi del piano per codice, ignorando spazi e maiuscole/minuscole
        tempFase = piano.Fasi.
            FirstOrDefault(Function(f) f.CodiceFase.Trim.ToUpper = codiceFase.Trim.ToUpper)

        'ristituisce la fase trovata o Nothing se non trovata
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

        'cerca il piano di lavoro per codice
        Dim piano As ClassPiano =
            TrovaPiano(
                codicePiano)
        'se il piano non esiste 
        If piano Is Nothing Then
            'genera un'eccezione e interrompe l'esecuzione della funzione
            Throw New Exception(
                "Piano non trovato.")

        End If

        'nel caso che la fase esista già per il piano di lavoro
        If TrovaFase(
            codicePiano,
            codiceFase) IsNot Nothing Then
            'genera un'eccezione e interrompe l'esecuzione della funzione
            Throw New Exception(
                "Fase già presente.")

        End If
        'crea un nuovo oggetto ClassFase con i dati forniti e i campi di creazione e stato impostati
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
        'aggiunge la nuova fase alla lista delle fasi del piano di lavoro
        piano.Fasi.Add(
            fase)
        'salva i dati aggiornati nel file XML
        Salva()

        Return fase

    End Function
    ''' <summary>
    ''' modifica una fase esistente aggiornando i campi ModificatoDa e DataUltimaModifica e salva il file XML
    ''' </summary>
    ''' <param name="fase"></param>
    Public Sub ModificaFase(
        fase As ClassFase)
        'imposta il campo ModificatoDa con il nome dell'utente corrente
        fase.ModificatoDa =
            Environment.UserName
        'imposa il campo DataUltimaModifica con la data e ora corrente
        fase.DataUltimaModifica =
            Now
        'esegue il salvataggio del file XML con i dati aggiornati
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
        'cerca la fase di un piano di lavoro per codice, restituisce Nothing se non trovata
        Dim fase =
            TrovaFase(
                codicePiano,
                codiceFase)

        If fase Is Nothing Then Exit Sub
        'imposta lo stato della fase a CANCELLATO e aggiorna i campi ModificatoDa e DataUltimaModifica con l'utente corrente e la data/ora corrente
        fase.Cancella(
            Environment.UserName)
        'salva i dati aggiornati nel file XML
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
        'cerca la fase di un piano di lavoro per codice, restituisce Nothing se non trovata
        Dim fase =
            TrovaFase(
                codicePiano,
                codiceFase)

        If fase Is Nothing Then Exit Sub
        'ripristina la fase impostando lo stato a ATTIVO e aggiornando i campi ModificatoDa e DataUltimaModifica con l'utente corrente e la data/ora corrente
        fase.Ripristina(
            Environment.UserName)
        'salva i dati aggiornati nel file XML
        Salva()

    End Sub

    Public Function GetElencoProgetti() As List(Of String)

        Dim progetti As New List(Of String)

        If Scheduler Is Nothing Then
            Return progetti
        End If

        For Each piano As ClassPiano In Scheduler.Piani

            Dim progetto As String =
            If(piano.Progetto, "").Trim()

            If progetto = "" Then Continue For

            Dim presente As Boolean = False

            For Each nome As String In progetti

                If String.Equals(
                nome,
                progetto,
                StringComparison.OrdinalIgnoreCase) Then

                    presente = True
                    Exit For

                End If

            Next

            If Not presente Then
                progetti.Add(progetto)
            End If

        Next

        progetti.Sort(StringComparer.CurrentCultureIgnoreCase)

        Return progetti

    End Function

#End Region

#Region "Utility"
    ''' <summary>
    ''' restituisce l'elenco dei piani di lavoro attivi
    ''' </summary>
    ''' <returns>elenco piani attivi</returns>
    Public Function GetPianiAttivi() As List(Of ClassPiano)
        'usa LINQ per filtrare la lista dei piani dello scheduler e restituire solo quelli con stato ATTIVO
        Return Scheduler.Piani.Where(
                Function(p) p.Stato = Enumerazioni.ATTIVO).
            ToList()

    End Function
    ''' <summary>
    ''' restituisce l'elenco dei piani di lavoro cancellati
    ''' </summary>
    ''' <returns>elenco piani cancellati</returns>
    Public Function GetPianiCancellati() As List(Of ClassPiano)
        'ritorna la lista dei piani di lavoro dello scheduler filtrata per quelli con stato CANCELLATO
        Return Scheduler.Piani.Where(
                Function(p) p.Stato = Enumerazioni.CANCELLATO).
            ToList()

    End Function

#End Region

End Module