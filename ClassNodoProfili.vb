Public Class ClassNodoProfili
    Public Sub New(ByVal PROFILOid As String, ByVal Descrizione As String, ByVal Note As String, ByVal utente As String, ByVal aggiornamento As String)
        _PROFILOid = PROFILOid
        _Descrizione = Descrizione
        _Note = Note
        _Utente = utente
        _Aggiornamento = aggiornamento

    End Sub
    Private _PROFILOid As String
    Private _Descrizione As String
    Private _Note As String
    Private _Utente As String
    Private _Aggiornamento As String

    Public Property PROFILOid() As String
        Get
            Return _PROFILOid
        End Get
        Set(ByVal value As String)
            _PROFILOid = value
        End Set

    End Property




    Public Property Descrizione() As String
        Get
            Return _Descrizione
        End Get
        Set(ByVal value As String)
            _Descrizione = value
        End Set

    End Property


    Public Property Note() As String
        Get
            Return _Note
        End Get
        Set(ByVal value As String)
            _Note = value
        End Set

    End Property

    Public Property Utente() As String
        Get
            Return _Utente
        End Get
        Set(ByVal value As String)
            _Utente = value
        End Set

    End Property

    Public Property Aggiornamento() As String
        Get
            Return _Aggiornamento
        End Get
        Set(ByVal value As String)
            _Aggiornamento = value
        End Set

    End Property


End Class
