Public Class ClassServerCaratteristiche

    '   TABLE [dbo].[ARK_J_Server_Caratteristiche](
    '	[SRCid] [int] IDENTITY(1,1) NOT NULL,
    '	[SRVid] [int] NULL,
    '	[CARid] [int] NULL,
    '	[SRCvalore] [nvarchar](50) NULL,
    '	[SRCnota] [nvarchar](255) NULL,
    '	[SRCaggior] [date] NULL,
    '	[SRCuser] [int] NULL
    ') ON [PRIMARY]

    Public Sub New(ByVal SRCId As Integer, ByVal SRVId As Integer, ByVal CARId As Integer, ByVal SRCValore As String, ByVal SRCNota As String, ByVal SRCAggior As Date, ByVal SRCUser As Integer)


        _SRCId = SRCId
        _SRVId = SRVId
        _CARId = CARId
        _SRCValore = SRCValore
        _SRCNota = SRCNota
        _SRCAggior = SRCAggior
        _SRCUser = SRCUser
        _Tabella = "ARK_J_Server_Caratteristiche"
        _TabKey = "SRCId"
    End Sub


    Private _SRCId As Integer

    Public Property SRCId() As Integer
        Get
            Return _SRCId
        End Get
        Set(ByVal value As Integer)
            _SRCId = value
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

    Private _CARId As Integer

    Public Property CARId() As Integer
        Get
            Return _CARId
        End Get
        Set(ByVal value As Integer)
            _CARId = value
        End Set

    End Property

    Private _SRCUser As Integer

    Public Property SRCUser() As Integer
        Get
            Return _SRCUser
        End Get
        Set(ByVal value As Integer)
            _SRCUser = value
        End Set

    End Property


    Private _SRCNota As String
    Public Property SRCNota() As String
        Get
            Return _SRCNota
        End Get
        Set(ByVal value As String)
            _SRCNota = value
        End Set


    End Property
    Private _SRCValore As String
    Public Property SRCValore() As String
        Get
            Return _SRCValore
        End Get
        Set(ByVal value As String)
            _SRCValore = value
        End Set


    End Property

    Private _SRCAggior As Date

    Public Property SRCAggior() As Date
        Get
            Return _SRCAggior
        End Get
        Set(ByVal value As Date)
            _SRCAggior = value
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
