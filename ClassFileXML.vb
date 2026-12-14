Imports System.Configuration
Imports System.IO
'aggiunta per leggere e scrivere file XML e importare la classe XmlDocument
Imports System.Xml

''' <summary>
''' Class that represents an XML file with properties such as description, file name, existence, last write time, size, and other related information. It provides methods to update the file path and check for the existence of the file.
''' </summary>
Public Class ClassFileXML
    ''' <summary>
    ''' descrizione del file
    ''' </summary>
    ''' <returns></returns>
    Public Property Descrizione As String
    ''' <summary>
    '''  nome e percorso completo del file attuale
    ''' </summary>
    ''' <returns></returns>
    Public Property FileName As String
    ''' <summary>
    '''  il file esiste
    ''' </summary>
    ''' <returns></returns>
    Public Property FileExists As Boolean
    ''' <summary>
    ''' data ora del file
    ''' </summary>
    ''' <returns></returns>
    Public Property LastWriteTime As DateTime
    ''' <summary>
    ''' dimensione del file
    ''' </summary>
    ''' <returns></returns>
    Public Property FileSize As Long
    ''' <summary>
    ''' solo nome del file
    ''' </summary>
    ''' <returns></returns>
    Public Property NomeDelFileeEstensione As String
    ''' <summary>
    '''  percorso completo del file remoto
    ''' </summary>
    ''' <returns></returns>
    Public Property PercorsoCompletoRemoteFileName As String
    ''' <summary>
    ''' percorso completo del file locale
    ''' </summary>
    ''' <returns></returns>
    Public Property PercorsoCompletoLocalFilename As String
    ''' <summary>
    ''' tempo di caricamento del file
    ''' </summary>
    ''' <returns></returns>
    Public Property TempoLoad As Integer
    ''' <summary>
    '''  numeri di record nel file
    ''' </summary>
    ''' <returns></returns>
    Public Property Nrecord As Integer
    ''' <summary>
    ''' esiste il file locale
    ''' </summary>
    ''' <returns></returns>
    Public Property FileLocalExists As Boolean
    ''' <summary>
    ''' data ora del file
    ''' </summary>
    ''' <returns></returns>
    Public Property FileLocalLastWriteTime As DateTime
    ''' <summary>
    ''' dimensione del file
    ''' </summary>
    ''' <returns></returns>
    Public Property FilelocalSize As Long

    ''' <summary>
    ''' documento XML associato al file, rappresentato come un oggetto XmlDocument. Questo permette di leggere, manipolare e salvare il contenuto del file XML in memoria.
    ''' </summary>
    ''' <returns></returns>
    Public Property Documento As XmlDocument
    ''' <summary>
    ''' Messaggio di errore associato al file XML, utile per la gestione degli errori durante la lettura o la scrittura del file.
    ''' </summary>
    ''' <returns></returns>
    Public Property MessaggioErrore As String


    ''' <summary>
    ''' Costruttore della classe ClassFileXML, inizializza le proprietà del file XML con i valori forniti e verifica l'esistenza del file.
    ''' </summary>
    ''' <param name="descriz">descrizione del oggetto xml</param>
    ''' <param name="PathLocal">path completo locale</param>
    ''' <param name="pathremoto">path completo remoto </param>
    ''' <param name="nomedelfile">solo nome ed estensione del file</param>
    Public Sub New(descriz As String, PathLocal As String, pathremoto As String, nomedelfile As String, messagErrore As String)
        Descrizione = descriz
        NomeDelFileeEstensione = nomedelfile
        'alla creazione il nome del file è quello remoto
        FileName = Path.Combine(pathremoto, NomeDelFileeEstensione)
        'ricostruisce i percorsi completi del file in remoto e in locale
        PercorsoCompletoRemoteFileName = Path.Combine(pathremoto, NomeDelFileeEstensione)
        PercorsoCompletoLocalFilename = Path.Combine(PathLocal, NomeDelFileeEstensione)

        Documento = New XmlDocument()

        ' verifica se il file remoto esiste e aggiorna le proprietà correlate
        FileExists = File.Exists(FileName)
        If FileExists Then
            Dim fileInfo As New FileInfo(FileName)
            LastWriteTime = fileInfo.LastWriteTime
            FileSize = fileInfo.Length
        Else
            'se non esiste il file remoto, imposta valori di default per la data di modifica e la dimensione
            LastWriteTime = DateTime.MinValue
            FileSize = 0
        End If

        ''se esiste il file locale, aggiorna le proprietà correlate, altrimenti imposta valori di default
        FileLocalExists = File.Exists(PercorsoCompletoLocalFilename)
        If FileLocalExists Then
            Dim filelocalInfo As New FileInfo(PercorsoCompletoLocalFilename)
            FileLocalLastWriteTime = filelocalInfo.LastWriteTime
            FilelocalSize = filelocalInfo.Length
        Else
            FileLocalLastWriteTime = DateTime.MinValue
            FilelocalSize = 0
        End If

        MessaggioErrore = messagErrore


        Nrecord = 0
    End Sub

    ''' <summary>
    ''' proprietà calcolata che restituisce la dimensione del file in kilobyte (KB) arrotondata per difetto.
    ''' </summary>
    ''' <returns>dimensione in kB</returns>
    Public ReadOnly Property FileSizeKB As Integer
        Get
            'Return Math.Floor(FileSize / 1024)
            Return CInt(FileSize \ 1024)
        End Get
    End Property
    ''' <summary>
    ''' aggiorna il percorso del file e le proprietà correlate (esistenza, data di modifica, dimensione)
    ''' </summary>
    ''' <param name="nuovoPercorso">nuovo percorso</param>
    Public Sub AggiornaPercorso(nuovoPercorso As String)
        'modifica il percoso del file
        FileName = nuovoPercorso
        'verifica esistenza del file
        FileExists = File.Exists(nuovoPercorso)
        'se esiste aggiorna data e dimensione correlate, altrimenti imposta valori di default
        If FileExists Then
            Dim fileInfo As New FileInfo(nuovoPercorso)
            LastWriteTime = fileInfo.LastWriteTime
            FileSize = fileInfo.Length
        Else
            LastWriteTime = DateTime.MinValue
            FileSize = 0
        End If
    End Sub


End Class
