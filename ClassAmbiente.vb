Public Class ClassAmbiente

    '   	CREATE TABLE [dbo].[ARK_Ambiente](
    '[AMBid] [int] IDENTITY(1,1) NOT NULL,
    '[AMBdescri] [nvarchar](20) NULL,
    '[AMBabbrev] [nvarchar](5) NULL,
    '[AMBaggior] [date] NULL,
    '[AMBuser] [int] NULL,

    Public Sub New(ByVal AMBId As Integer, ByVal AMBDescri As String, ByVal AMBAbbrev As String, ByVal AMBAggior As Date, ByVal AMBUser As Integer)


        _AMBId = AMBId
        _AMBDescri = AMBDescri
        _AMBAbbrev = AMBAbbrev
        _AMBAggior = AMBAggior
        _AMBUser = AMBUser
        _Tabella = "ARK_Ambiente"
        _TabKey = "AMBId"

    End Sub

    Private _AMBId As Integer

    Public Property AMBId() As Integer
        Get
            Return _AMBId
        End Get
        Set(ByVal value As Integer)
            _AMBId = value
        End Set

    End Property

    Private _AMBUser As Integer

    Public Property ABMUser() As Integer
        Get
            Return _AMBUser
        End Get
        Set(ByVal value As Integer)
            _AMBUser = value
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
    Private _AMBAbbrev As String
    Public Property AMBAbbrev() As String
        Get
            Return _AMBAbbrev
        End Get
        Set(ByVal value As String)
            _AMBAbbrev = value
        End Set


    End Property

    Private _AMBAggior As Date

    Public Property AMBaggior() As Date
        Get
            Return _AMBAggior
        End Get
        Set(ByVal value As Date)
            _AMBAggior = value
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
