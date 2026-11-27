Public Class ClassCaratteristica

    '[CARid] [int] IDENTITY(1,1) NOT NULL,
    '[CARDescri] [varchar](50) NULL,
    '[CARAbbrev] [varchar](10) NULL,
    '[CARAggior] [date] NULL,
    '[CARUser] [int] NULL,

    Public Sub New(ByVal CARId As Integer, ByVal CARDescri As String, ByVal CARAbbrev As String, ByVal CARAggior As Date, ByVal CARUser As Integer, ByVal CARUnivoco As Integer)


        _CARId = CARId
        _CARDescri = CARDescri
        _CARAbbrev = CARAbbrev
        _CARAggior = CARAggior
        _CARUser = CARUser
        _CARUnivoco = CARUnivoco
        _Tabella = "ARK_Caratteristica"
        _TabKey = "CARId"

    End Sub

    Private _CARId As Integer

    Public Property CARId() As Integer
        Get
            Return _CARId
        End Get
        Set(ByVal value As Integer)
            _CARId = value
        End Set

    End Property

    Private _CARUser As Integer

    Public Property CARUser() As Integer
        Get
            Return _CARUser
        End Get
        Set(ByVal value As Integer)
            _CARUser = value
        End Set

    End Property



    Private _CARUnivoco As Integer
    ''20210128 aggiunto campo per elementi univoci in join 
    Public Property CARUnivoco() As Integer
        Get
            Return _CARUnivoco
        End Get
        Set(ByVal value As Integer)
            _CARUnivoco = value
        End Set

    End Property

    Private _CARDescri As String
    Public Property CARDescri() As String
        Get
            Return _CARDescri
        End Get
        Set(ByVal value As String)
            _CARDescri = value
        End Set


    End Property
    Private _CARAbbrev As String
    Public Property CARAbbrev() As String
        Get
            Return _CARAbbrev
        End Get
        Set(ByVal value As String)
            _CARAbbrev = value
        End Set


    End Property

    Private _CARAggior As Date

    Public Property CARAggior() As Date
        Get
            Return _CARAggior
        End Get
        Set(ByVal value As Date)
            _CARAggior = value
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
