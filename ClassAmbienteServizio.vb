Public Class ClassAmbienteServizio

    '  CREATE TABLE [dbo].[ARK_J_AmbienteServizio](
    '[AMSid] [int] IDENTITY(1,1) NOT NULL,
    '[SERid] [int] NULL,
    '[AMBid] [int] NULL,
    '[AMSaggior] [date] NULL,
    '[AMSuser] [int] NULL,

    Public Sub New(ByVal AMSId As Integer, ByVal SERId As String, ByVal AMBId As String, ByVal AMSAggior As Date, ByVal AMSUser As Integer)


        _AMSId = AMSId
        _SERId = SERId
        _AMBId = AMBId
        _AMSAggior = AMSAggior
        _AMSUser = AMSUser
        _Tabella = "ARK_J_AmbienteServizio"
        _TabKey = "AMSId"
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

    Private _AMBId As Integer

    Public Property AMBId() As Integer
        Get
            Return _AMBId
        End Get
        Set(ByVal value As Integer)
            _AMBId = value
        End Set

    End Property


    Private _SERId As Integer

    Public Property SERId() As Integer
        Get
            Return _SERId
        End Get
        Set(ByVal value As Integer)
            _SERId = value
        End Set

    End Property

    Private _AMSUser As Integer

    Public Property AMSUser() As Integer
        Get
            Return _AMSUser
        End Get
        Set(ByVal value As Integer)
            _AMSUser = value
        End Set

    End Property




    Private _AMSAggior As Date

    Public Property AMSaggior() As Date
        Get
            Return _AMSAggior
        End Get
        Set(ByVal value As Date)
            _AMSAggior = value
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
