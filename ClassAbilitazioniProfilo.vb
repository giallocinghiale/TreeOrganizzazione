''' <summary>
''' Classe relativa alla tabella che contiene le abilitazioni assegnate a ogni profilo
''' </summary>
''' <remarks></remarks>
Public Class ClassAbilitazioniProfilo
    Private _ID As String
    Private _PROFILOid As String
    Private _Tipologia As String
    Private _Valore As String
    Private _Note As String
    Private _Stato As String
    Private _Utente As String
    Private _Aggiornamento As String


#Region " Proprietà "
    'byval ID As String,
    Public Property ID() As String
        Get
            Return _ID
        End Get
        Set(ByVal value As String)
            _ID = value
        End Set

    End Property
    'byval PROFILOid As String,
    Public Property PROFILOid() As String
        Get
            Return _PROFILOid
        End Get
        Set(ByVal value As String)
            _PROFILOid = value
        End Set

    End Property
    'byval Tipologia As String,
    Public Property Tipologia() As String
        Get
            Return _Tipologia
        End Get
        Set(ByVal value As String)
            _Tipologia = value
        End Set

    End Property
    'byval Valore As String,
    Public Property Valore() As String
        Get
            Return _Valore
        End Get
        Set(ByVal value As String)
            _Valore = value
        End Set

    End Property
    'byval Note As String,
    Public Property Note() As String
        Get
            Return _Note
        End Get
        Set(ByVal value As String)
            _Note = value
        End Set

    End Property
    'byval Stato As String,
    Public Property Stato() As String
        Get
            Return _Stato
        End Get
        Set(ByVal value As String)
            _Stato = value
        End Set

    End Property
    'byval Utente As String,
    Public Property Utente() As String
        Get
            Return _Utente
        End Get
        Set(ByVal value As String)
            _Utente = value
        End Set

    End Property
    'byval Aggiornamento as string
    Public Property Aggiornamento() As String
        Get
            Return _Aggiornamento
        End Get
        Set(ByVal value As String)
            _Aggiornamento = value
        End Set

    End Property
#End Region


#Region " Costruttore "
    Public Sub New(ByVal ID As String, ByVal PROFILOid As String, ByVal Tipologia As String, ByVal Valore As String, ByVal Note As String, ByVal Stato As String, ByVal Utente As String, ByVal Aggiornamento As String)
        _ID = ID
        _PROFILOid = PROFILOid
        _Tipologia = Tipologia
        _Valore = Valore
        _Note = Note
        _Stato = Stato
        _Utente = Utente
        _Aggiornamento = Aggiornamento
    End Sub
#End Region

#Region " Distruttori "
    Protected Overrides Sub Finalize()

        'distrugge gli oggetti
        MyBase.Finalize()
        _ID = Nothing
        _PROFILOid = Nothing
        _Tipologia = Nothing
        _Valore = Nothing
        _Note = Nothing
        _Stato = Nothing
        _Utente = Nothing
        _Aggiornamento = Nothing
    End Sub
#End Region

End Class
