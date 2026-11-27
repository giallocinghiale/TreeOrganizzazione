Public Class ClassVAmbienteServizio_Server

    '[SSRid]
    '  ,[SERDescri]
    '  ,[AMBdescri]
    '  ,[SRVName]
    '  ,[SRVDescri]
    '  ,[SSRAggior]
    '  ,[SSRuser]

    Public Sub New(ByVal SSRId As Integer, ByVal SERdescri As String, ByVal AMBDescri As String, ByVal SRVName As String, ByVal SRVDescri As String, ByVal SSRAggior As Date, ByVal SSRUser As Integer)

        _SSRId = SSRId
        _SERDescri = SERdescri
        _AMBdescri = AMBDescri
        _SRVName = SRVName
        _SRVDescri = SRVDescri
        _SSRAggior = SSRAggior
        _SSRUser = SSRUser
        _Tabella = "V_ARK_AmbienteServizio_Server"

    End Sub

    Private _SSRId As Integer

    Public Property SSRId() As Integer
        Get
            Return _SSRId
        End Get
        Set(ByVal value As Integer)
            _SSRId = value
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

    Private _AMBDescri As String

    Public Property AMBDescri() As String
        Get
            Return _AMBDescri
        End Get
        Set(ByVal value As String)
            _AMBDescri = value
        End Set

    End Property

    Private _SRVName As String

    Public Property SRVName() As String
        Get
            Return _SRVName
        End Get
        Set(ByVal value As String)
            _SRVName = value
        End Set

    End Property

    Private _SRVDescri As String

    Public Property SRVDescri() As String
        Get
            Return _SRVDescri
        End Get
        Set(ByVal value As String)
            _SRVDescri = value
        End Set

    End Property


    Private _SSRUser As Integer

    Public Property SSRUser() As Integer
        Get
            Return _SSRUser
        End Get
        Set(ByVal value As Integer)
            _SSRUser = value
        End Set

    End Property

    Private _SSRAggior As Date

    Public Property SSRaggior() As Date
        Get
            Return _SSRAggior
        End Get
        Set(ByVal value As Date)
            _SSRAggior = value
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

End Class
