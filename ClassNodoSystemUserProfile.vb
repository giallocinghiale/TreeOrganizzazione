Public Class ClassNodoSystemUserProfile

    Public Sub New(ByVal SUSid As Integer, ByVal SPRid As Integer, ByVal SUPaggior As String, ByVal SPRdescri As String, ByVal SUPutente As String)
        _SUSid = SUSid
        _SPRid = SPRid

        _SUPaggior = SUPaggior
        _SPRdescri = SPRdescri
        _SUPutente = SUPutente

    End Sub
    Private _SUSid As Integer
    Public Property SUSid() As Integer
        Get
            Return _SUSid
        End Get
        Set(ByVal value As Integer)
            _SUSid = value
        End Set

    End Property
    Private _SPRid As Integer
    Public Property SPRid() As Integer
        Get
            Return _SPRid
        End Get
        Set(ByVal value As Integer)
            _SPRid = value
        End Set

    End Property

    Private _SPRdescri As String
    Public Property SPRdescri() As String
        Get
            Return _SPRdescri
        End Get
        Set(ByVal value As String)
            _SPRdescri = value
        End Set
    End Property

    Private _SUPutente As String
    Public Property SUPutente() As String
        Get
            Return _SUPutente
        End Get
        Set(ByVal value As String)
            _SUPutente = value
        End Set

    End Property


    Private _SUPaggior As String
    Public Property SUPaggior() As String
        Get
            Return _SUPaggior
        End Get
        Set(ByVal value As String)
            _SUPaggior = value
        End Set

    End Property





End Class
