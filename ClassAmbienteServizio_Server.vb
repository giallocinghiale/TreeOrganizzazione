Public Class ClassAmbienteServizio_Server

    'CREATE TABLE [dbo].[ARK_J_AmbienteServizio_Server](
    '	[SSRid] [int] IDENTITY(1,1) NOT NULL,
    '	[SRVid] [int] NULL,
    '	[AMSid] [int] NULL,
    '	[SSRAggior] [date] NULL,
    '	[SSRuser] [int] NULL,

    Public Sub New(ByVal SSRId As Integer, ByVal SRVId As String, ByVal AMSId As String, ByVal SSRAggior As Date, ByVal SSRUser As Integer)


        _AMSId = AMSId
        _SSRId = SSRId
        _SRVId = SRVId
        _SSRAggior = SSRAggior
        _SSRUser = SSRUser
        _Tabella = "ARK_J_AmbienteServizio_Server"
        _TabKey = "SSRId"

    End Sub

    Private _AMSId As Integer

    Public Property AMSId() As Integer
        Get
            Return _AMSId
        End Get
        Set(ByVal value As Integer)
            _AMSId = value
        End Set

    End Property
    Private _SSRId As Integer

    Public Property SSRId() As Integer
        Get
            Return _SSRId
        End Get
        Set(ByVal value As Integer)
            _SSRId = value
        End Set

    End Property

    Private _SRVId As Integer

    Public Property SRVId() As Integer
        Get
            Return _SRVId
        End Get
        Set(ByVal value As Integer)
            _SRVId = value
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
