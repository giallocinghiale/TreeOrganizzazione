Public Class ClassNodoReportProcessing


    Public Sub New(
 ByVal RPRid As Integer,
 ByVal ABI As String,
 ByVal RAPid As Integer,
 ByVal RAPfile As String,
 ByVal Matricola As String,
 ByVal Utente As String,
 ByVal TipoReport As String,
 ByVal Aggiornato As String,
 ByVal Stato As String,
 ByVal Parametri As String,
 ByVal Messaggio As String,
 ByVal Progress As String)

        _RPRid = RPRid
        _ABI = ABI
        _RAPid = RAPid
        _RAPfile = RAPfile
        _Matricola = Matricola
        _Utente = Utente
        _TipoReport = TipoReport
        _Aggiornato = Aggiornato
        _Stato = Stato
        _Parametri = Parametri
        _Messaggio = Messaggio
        _Progress = Progress

    End Sub




    Private _RPRid As Integer
    Public Property RPRid() As Integer
        Get
            Return _RPRid
        End Get
        Set(ByVal value As Integer)
            _RPRid = value
        End Set

    End Property
    Private _ABI As String


    Public Property ABI() As String
        Get
            Return _ABI
        End Get
        Set(ByVal value As String)
            _ABI = value
        End Set


    End Property
    Private _RAPid As Integer
    Public Property RAPid() As Integer
        Get
            Return _RAPid
        End Get
        Set(ByVal value As Integer)
            _RAPid = value
        End Set


    End Property





    Private _RAPfile As String
    Public Property RAPfile() As String
        Get
            Return _RAPfile
        End Get
        Set(ByVal value As String)
            _RAPfile = value
        End Set


    End Property





    Private _Matricola As String
    Public Property Matricola() As String
        Get
            Return _Matricola
        End Get
        Set(ByVal value As String)
            _Matricola = value
        End Set


    End Property


    Private _Utente As String
    Public Property Utente() As String
        Get
            Return _Utente
        End Get
        Set(ByVal value As String)
            _Utente = value
        End Set


    End Property
    Private _TipoReport As String
    Public Property TipoReport() As String
        Get
            Return _TipoReport
        End Get
        Set(ByVal value As String)
            _TipoReport = value
        End Set

    End Property

    Private _Parametri As String
    Public Property Parametri() As String
        Get
            Return _Parametri
        End Get
        Set(ByVal value As String)
            _Parametri = value
        End Set


    End Property



    Private _Stato As String

    Public Property Stato() As String
        Get
            Return _Stato
        End Get
        Set(ByVal value As String)
            _Stato = value
        End Set
    End Property




    Private _Aggiornato As String

    Public Property Aggiornato() As String
        Get
            Return _Aggiornato
        End Get
        Set(ByVal value As String)
            _Aggiornato = value
        End Set
    End Property


    Private _Messaggio As String

    Public Property Messaggio() As String
        Get
            Return _Messaggio
        End Get
        Set(ByVal value As String)
            _Messaggio = value
        End Set
    End Property


    Private _Progress As Integer
    Public Property Progress() As Integer
        Get
            Return _Progress
        End Get
        Set(ByVal value As Integer)
            _Progress = value
        End Set

    End Property

End Class
