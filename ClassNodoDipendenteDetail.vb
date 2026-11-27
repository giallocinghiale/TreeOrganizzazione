Public Class ClassNodoDipendenteDetail


    Private _DIPid As Integer
    Private _Descri As String
    Private _FAMdescri As String
    Private _DIDutente As String
    Private _DIDaggior As String
    ''' <summary>
    ''' crea nuovo oggetto di tipo DipendenteDetail
    ''' </summary>
    ''' <param name="DIPid">id del dipendente da tabella dipendente</param>
    ''' <param name="Descri">contenuto del record a seconda della family</param>
    ''' <param name="FAMdescri">descrizione della family</param>
    ''' <param name="DIDutente">utente che ha aggiornato il record</param>
    ''' <param name="DIDaggior">data aggiornamento</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal DIPid As Integer, ByVal Descri As String, ByVal FAMdescri As String, ByVal DIDutente As String, ByVal DIDaggior As String)
        _DIPid = DIPid
        _Descri = Descri
        _FAMdescri = FAMdescri
        _DIDutente = DIDutente
        _DIDaggior = DIDaggior

    End Sub

    ''' <summary>
    ''' restituisce DIPid dell'utente
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property DIPid() As Integer
        Get
            Return _DIPid
        End Get
        Set(ByVal value As Integer)
            _DIPid = value
        End Set

    End Property



    ''' <summary>
    ''' restituisce descrizione della family
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property FAMdescri() As String
        Get
            Return _FAMdescri
        End Get
        Set(ByVal value As String)
            _FAMdescri = value
        End Set

    End Property

    ''' <summary>
    ''' restituisce descrizione del record 
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Descri() As String
        Get
            Return _Descri
        End Get
        Set(ByVal value As String)
            _Descri = value
        End Set

    End Property


    ''' <summary>
    ''' utente che ha effettuato l'ultima modifica
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property DIDutente() As String
        Get
            Return _DIDutente
        End Get
        Set(ByVal value As String)
            _DIDutente = value
        End Set

    End Property
    ''' <summary>
    ''' data ultimo aggiornamento
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property DIDaggior() As String
        Get
            Return _DIDaggior
        End Get
        Set(ByVal value As String)
            _DIDaggior = value
        End Set

    End Property
End Class
