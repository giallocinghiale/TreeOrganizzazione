''' <summary>
''' classe per la gestione dei file INI
''' </summary>
Public Class ClsINI

    Private m_NomeFileIni As String ' nome del file ini

#Region "API"
    ' per la lettura e la scrittura dei file ini
    Declare Function GetPrivateProfileString Lib "kernel32" Alias "GetPrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As String, ByVal lpDefault As String, ByVal lpReturnedString As String, ByVal nSize As Integer, ByVal lpFileName As String) As Integer
    Declare Function WritePrivateProfileString Lib "kernel32" Alias "WritePrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As String, ByVal lpString As String, ByVal lpFileName As String) As Integer
#End Region

#Region "Proprietà"

    ''' <summary>
    ''' nome del file INI da leggere o scrivere
    ''' </summary>
    ''' <returns></returns>
    Public Property NomeFileIni() As String
        Get
            'ritorna il nome del File Ini

            Return m_NomeFileIni
        End Get
        Set(ByVal Value As String)
            'setta il nome del File Ini

            'se il valore è cambiato ...
            If (m_NomeFileIni <> Value) Then
                'setta il nome del File Ini
                m_NomeFileIni = Value

            End If
        End Set
    End Property
#End Region

#Region "Metodi"

    ''' <summary>Scrivi sul file INI</summary>
    ''' <param name="strCapitolo">Tag del Capitolo</param>
    ''' <param name="strVariabile">Nome della variabile</param>
    ''' <param name="strValore">Valore della variabile</param>
    ''' <remarks></remarks>
    Public Sub Scrivi_INI(ByRef strCapitolo As String, ByRef strVariabile As String, ByRef strValore As String)
        'scrivo il valore nel file INI
        WritePrivateProfileString(strCapitolo, strVariabile, strValore, m_NomeFileIni)
    End Sub

    ''' <summary>
    ''' Leggi dal file INI il valore della variabile specificata nel capitolo specificato
    ''' </summary>
    ''' <param name="strCapitolo">Tag del Capitolo</param>
    ''' <param name="strVariabile">Nome della variabile</param>
    ''' <returns></returns>
    Public Function Leggi_INI(ByRef strCapitolo As String, ByRef strVariabile As String) As String

        Dim ValoreDiRitorno As String
        Dim ValoreLetto As Object
        ' preparo lo spazio per la lettura del dato
        ValoreDiRitorno = Space(500)

        'leggo il valore tramite la funzione dell'API
        ValoreLetto = GetPrivateProfileString(strCapitolo, strVariabile, "", ValoreDiRitorno, 500, m_NomeFileIni)

        'ricavo i dati effettivamente letti
        ValoreDiRitorno = Left(ValoreDiRitorno, ValoreLetto)
        'tolgo eventuali spazi
        ValoreDiRitorno = LTrim(RTrim(ValoreDiRitorno))

        'ritorna il valore
        Return ValoreDiRitorno
    End Function

#End Region

#Region "Costruttore"
    ''' <summary>
    ''' New - Costruttore della classe clsINI, inizializza il nome del file INI con il valore fornito.
    ''' </summary>
    ''' <param name="NomeFile"></param>
    Public Sub New(ByVal NomeFile As String)
        ' assegno il valore del file
        m_NomeFileIni = NomeFile

    End Sub
#End Region

#Region "Distruttore"
    Protected Overrides Sub Finalize()
        'distrugge gli oggetti
        MyBase.Finalize()
        m_NomeFileIni = Nothing
    End Sub
#End Region

End Class
