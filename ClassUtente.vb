''' <summary>
''' Classe che rappresenta un utente con le sue proprietà principali come nome, dominio, nome del PC,
''' indirizzo IP, indirizzo MAC e data dell'ultimo accesso.
''' </summary>
Public Class ClassUtente

    Private _NomeUtente As String
    Private _DominioUtente As String
    Private _NomePC As String
    Private _IP As String
    Private _MacAddress As String
    Private _DataUltimoLog As DateTime
    ''' <summary>
    ''' costruttore della classe ClassUtente
    ''' </summary>
    ''' <param name="NomeUtente"></param>
    ''' <param name="DominioUtente"></param>
    ''' <param name="NomePC"></param>
    ''' <param name="IP"></param>
    ''' <param name="MacAddress"></param>
    ''' <param name="DataUltimoLog"></param>
    Public Sub New(ByVal NomeUtente As String,
                   ByVal DominioUtente As String,
                   ByVal NomePC As String,
                   ByVal IP As String,
                   ByVal MacAddress As String,
                   ByVal DataUltimoLog As DateTime)

        _NomeUtente = NomeUtente
        _DominioUtente = DominioUtente
        _NomePC = NomePC
        _IP = IP
        _MacAddress = MacAddress
        _DataUltimoLog = DataUltimoLog

    End Sub

    Public Property NomeUtente() As String
        Get
            Return _NomeUtente
        End Get
        Set(ByVal value As String)
            _NomeUtente = value
        End Set
    End Property

    Public Property DominioUtente() As String
        Get
            Return _DominioUtente
        End Get
        Set(ByVal value As String)
            _DominioUtente = value
        End Set
    End Property

    Public Property NomePC() As String
        Get
            Return _NomePC
        End Get
        Set(ByVal value As String)
            _NomePC = value
        End Set
    End Property

    Public Property IP() As String
        Get
            Return _IP
        End Get
        Set(ByVal value As String)
            _IP = value
        End Set
    End Property

    Public Property MacAddress() As String
        Get
            Return _MacAddress
        End Get
        Set(ByVal value As String)
            _MacAddress = value
        End Set
    End Property

    Public Property DataUltimoLog() As DateTime
        Get
            Return _DataUltimoLog
        End Get
        Set(ByVal value As DateTime)
            _DataUltimoLog = value
        End Set
    End Property

End Class