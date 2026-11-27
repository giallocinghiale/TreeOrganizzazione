Public Class ClassServizio


    Public Sub New(ByVal SERId As Integer, ByVal SERDescri As String, ByVal SERAbbrev As String, _
                   ByVal SERAggior As Date, ByVal SERUser As Integer)


        _SERid = SERId
        _SERdescri = SERDescri
        _SERabbrev = SERAbbrev
        _SERAggior = SERaggior
        _SERuser = SERUser
        _Tabella = "ARK_Servizio"
        _TabKey = "SERId"
    End Sub

    Private _SERId As Integer

    Public Property SERid() As Integer
        Get
            Return _SERid
        End Get
        Set(ByVal value As Integer)
            _SERid = value
        End Set

    End Property

    Private _SERUser As Integer

    Public Property SERUser() As Integer
        Get
            Return _SERUser
        End Get
        Set(ByVal value As Integer)
            _SERUser = value
        End Set

    End Property


    Private _SERDescri As String
    Public Property SERDescri() As String
        Get
            Return _SERDescri
        End Get
        Set(ByVal value As String)
            _SERDescri = value
        End Set


    End Property
    Private _SERAbbrev As String
    Public Property SERAbbrev() As String
        Get
            Return _SERAbbrev
        End Get
        Set(ByVal value As String)
            _SERAbbrev = value
        End Set

    End Property
    Private _SERAggior As Date

    Public Property SERAggior() As Date
        Get
            Return _SERAggior
        End Get
        Set(ByVal value As Date)
            _SERAggior = value
        End Set
    End Property
    Private _Tabella As String
    Public Property Tabella() As String
        Get
            Return _Tabella
        End Get
        Set(ByVal value As String)
            _Tabella = value
        End Set


    End Property
    Private _TabKey As String
    Public Property TabKey() As String
        Get
            Return _TabKey
        End Get
        Set(ByVal value As String)
            _TabKey = value
        End Set


    End Property
End Class
