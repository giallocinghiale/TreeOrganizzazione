Public Class ClassServer

    '   	[SRVid] [int] IDENTITY(1,1) NOT NULL,
    '[SRVName] [nvarchar](100) NULL,
    '[SRVIP] [varchar](50) NULL,
    '[SRVDescri] [nvarchar](100) NULL,
    '[SRVAggior] [datetime] NULL,
    '[SRVuser] [int] NULL,

    Public Sub New(ByVal SRVId As Integer, ByVal SRVName As String, ByVal SRVIp As String, _
                   ByVal SRVDescri As String, ByVal SRVAggior As Date, ByVal SRVUser As Integer)


        _SRVid = SRVId
        _SRVname = SRVName
        _SRVip = SRVIp
        _SRVdescri = SRVDescri
        _SRVAggior = SRVaggior
        _SRVuser = SRVUser
        _Tabella = "ARK_Server"
        _TabKey = "SRVId"
    End Sub

    Private _SRVId As Integer

    Public Property SRVid() As Integer
        Get
            Return _SRVId
        End Get
        Set(ByVal value As Integer)
            _SRVId = value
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
    Private _SRVIp As String
    Public Property SRVIp() As String
        Get
            Return _SRVIp
        End Get
        Set(ByVal value As String)
            _SRVIp = value
        End Set


    End Property


    Private _SRVUser As Integer

    Public Property SRVUser() As Integer
        Get
            Return _SRVUser
        End Get
        Set(ByVal value As Integer)
            _SRVUser = value
        End Set

    End Property
    Private _SRVAggior As Date

    Public Property SRVAggior() As Date
        Get
            Return _SRVAggior
        End Get
        Set(ByVal value As Date)
            _SRVAggior = value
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
